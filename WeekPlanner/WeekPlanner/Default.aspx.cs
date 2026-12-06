using System;                         // Базовые типы .NET: EventArgs, Convert и другие.
using System.Collections.Generic;    // Нужен для List<T> — списка объектов.
using System.Linq;                   // Нужен для LINQ: Where, OrderBy, Count, Max, FirstOrDefault.

namespace WeekPlanner                // Пространство имён объединяет классы нашего проекта.
{
    // partial означает, что класс Default разделён на несколько файлов:
    // логика находится здесь, а поля серверных элементов создаёт файл Default.aspx.designer.cs.
    // Наследование от Page превращает класс в страницу ASP.NET Web Forms.
    public partial class Default : System.Web.UI.Page
    {
        // ПОДСКАЗКА: Session — серверное хранилище для данных одного пользовательского сеанса.
        // Благодаря Session список задач не нужно создавать заново при каждом AJAX-запросе.
        // Свойство Tasks возвращает существующий список или создаёт пустой при первом обращении.
        private List<PlannerTask> Tasks
        {
            get                         // get выполняется, когда мы читаем значение Tasks.
            {
                // Если в Session ещё нет записи с ключом "Tasks", список пока не создан.
                if (Session["Tasks"] == null)
                {
                    // Создаём пустой список и сохраняем его в Session.
                    Session["Tasks"] = new List<PlannerTask>();
                }

                // Извлекаем список из Session.
                // Приведение (List<PlannerTask>) нужно, потому что Session хранит object.
                return (List<PlannerTask>)Session["Tasks"];
            }
        }

        // Page_Load — стандартное событие ASP.NET: оно срабатывает при загрузке страницы.
        protected void Page_Load(object sender, EventArgs e)
        {
            // IsPostBack = false — пользователь открыл страницу впервые.
            // IsPostBack = true — страница уже отправляла данные на сервер (например, нажали кнопку).
            // Знак ! означает НЕ, поэтому условие выполняется только при первом открытии.
            if (!IsPostBack)
            {
                txtTime.Text = "09:00"; // Устанавливаем удобное время по умолчанию.
                BindTasks();             // Показываем задачи выбранного дня (сначала список пустой).
            }
        }

        // BindTasks — вспомогательный метод: выбирает задачи для текущего дня и выводит их в GridView.
        // Он вызывается после добавления, удаления, смены статуса или выбора другого дня.
        private void BindTasks()
        {
            // SelectedValue — значение выбранного пункта выпадающего списка ddlDay.
            string selectedDay = ddlDay.SelectedValue;

            // LINQ-запрос к списку задач:
            // Where оставляет только задачи выбранного дня;
            // OrderBy сортирует их по времени;
            // ToList выполняет запрос и создаёт готовый список для таблицы.
            List<PlannerTask> dayTasks = Tasks
                .Where(task => task.Day == selectedDay)
                .OrderBy(task => task.Time)
                .ToList();

            // DataSource задаёт источник данных для GridView (таблицы ASP.NET).
            gvTasks.DataSource = dayTasks;
            // DataBind связывает данные с колонками и строками таблицы.
            gvTasks.DataBind();

            // Count с условием считает только выполненные задачи (IsDone == true).
            int completedCount = dayTasks.Count(task => task.IsDone);
            // Показываем небольшую статистику под заголовком таблицы.
            lblSummary.Text = "Всего задач: " + dayTasks.Count + " | Выполнено: " + completedCount;
        }

        // Этот обработчик связан со списком дней в Default.aspx через OnSelectedIndexChanged.
        // Он срабатывает, когда пользователь выбирает другой день недели.
        protected void ddlDay_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMessage.Text = ""; // Убираем сообщение, оставшееся от предыдущего действия.
            BindTasks();           // Обновляем таблицу для нового выбранного дня.
        }

        // Этот обработчик связан с кнопкой "Добавить" через OnClick="btnAdd_Click".
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            // Берём описание задачи. Trim удаляет пробелы по краям строки.
            string description = txtDescription.Text.Trim();
            // Берём время из поля txtTime.
            string taskTime = txtTime.Text;

            // Проверяем описание, чтобы нельзя было добавить пустую задачу.
            if (description.Length == 0)
            {
                lblMessage.Text = "Сначала введи описание задачи."; // Сообщаем об ошибке.
                return; // Прерываем метод: ниже создание задачи уже не выполняется.
            }

            // Проверяем, что пользователь выбрал или ввёл время.
            if (string.IsNullOrWhiteSpace(taskTime))
            {
                lblMessage.Text = "Выбери время выполнения задачи.";
                return; // Без времени задачу не добавляем.
            }

            // Создаём новый ID:
            // если список пуст — начинаем с 1;
            // иначе берём максимальный существующий ID и прибавляем 1.
            // Запись condition ? value1 : value2 называется тернарным (условным) оператором.
            int newId = Tasks.Count == 0 ? 1 : Tasks.Max(task => task.Id) + 1;

            // Создаём новый объект модели PlannerTask.
            // Фигурные скобки после new PlannerTask — инициализатор свойств объекта.
            PlannerTask newTask = new PlannerTask
            {
                Id = newId,                    // Уникальный идентификатор задачи.
                Day = ddlDay.SelectedValue,    // День недели из выпадающего списка.
                Time = taskTime,               // Время из поля ввода.
                Description = description,    // Текст задачи.
                IsDone = false                 // Новая задача ещё не выполнена.
            };

            Tasks.Add(newTask);               // Добавляем объект в общий список в Session.
            txtDescription.Text = "";        // Очищаем поле описания после успешного добавления.
            lblMessage.Text = "Задача успешно добавлена!"; // Показываем результат пользователю.
            BindTasks();                      // Перерисовываем таблицу и статистику.
        }

        // RowCommand — событие GridView, которое срабатывает при нажатии на кнопку/ссылку внутри строки.
        // Здесь обрабатываем две команды: Toggle (сменить статус) и RemoveTask (удалить задачу).
        protected void gvTasks_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            // В Default.aspx в CommandArgument передаётся Id задачи из текущей строки таблицы.
            // Convert.ToInt32 преобразует это значение в целое число.
            int taskId = Convert.ToInt32(e.CommandArgument);

            // Ищем в списке объект с нужным ID.
            // FirstOrDefault возвращает найденную задачу или null, если ничего не найдено.
            PlannerTask selectedTask = Tasks.FirstOrDefault(task => task.Id == taskId);

            // Защита: если задача не найдена, дальше выполнять действия нельзя.
            if (selectedTask == null)
            {
                return; // Завершаем метод без изменений.
            }

            // CommandName="Toggle" задан у ссылки "Готово/Вернуть" в Default.aspx.
            if (e.CommandName == "Toggle")
            {
                // Меняем true на false или false на true.
                // Так можно отметить задачу выполненной или вернуть её в запланированные.
                selectedTask.IsDone = !selectedTask.IsDone;
            }
            // CommandName="RemoveTask" задан у ссылки "Удалить".
            else if (e.CommandName == "RemoveTask")
            {
                Tasks.Remove(selectedTask); // Удаляем найденную задачу из списка.
            }

            BindTasks(); // После любого изменения заново показываем актуальный список.
        }
    }
}
