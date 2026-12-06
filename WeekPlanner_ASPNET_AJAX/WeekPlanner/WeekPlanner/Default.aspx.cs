using System;
using System.Collections.Generic;
using System.Linq;

namespace WeekPlanner
{
    public partial class Default : System.Web.UI.Page
    {
        // Свойство возвращает список задач, сохранённый в Session для текущего пользователя.
        private List<PlannerTask> Tasks
        {
            get
            {
                if (Session["Tasks"] == null)
                {
                    Session["Tasks"] = new List<PlannerTask>();
                }

                return (List<PlannerTask>)Session["Tasks"];
            }
        }

        // Этот метод вызывается при загрузке страницы.
        protected void Page_Load(object sender, EventArgs e)
        {
            // IsPostBack равен false только при первом открытии страницы.
            if (!IsPostBack)
            {
                txtTime.Text = "09:00";
                BindTasks();
            }
        }

        // Метод показывает в таблице задачи только выбранного дня.
        private void BindTasks()
        {
            string selectedDay = ddlDay.SelectedValue;

            List<PlannerTask> dayTasks = Tasks
                .Where(task => task.Day == selectedDay)
                .OrderBy(task => task.Time)
                .ToList();

            gvTasks.DataSource = dayTasks;
            gvTasks.DataBind();

            int completedCount = dayTasks.Count(task => task.IsDone);
            lblSummary.Text = "Всего задач: " + dayTasks.Count + " | Выполнено: " + completedCount;
        }

        // Событие вызывается, когда пользователь выбирает другой день недели.
        protected void ddlDay_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblMessage.Text = "";
            BindTasks();
        }

        // Событие вызывается нажатием кнопки «Добавить».
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            string description = txtDescription.Text.Trim();
            string taskTime = txtTime.Text;

            if (description.Length == 0)
            {
                lblMessage.Text = "Сначала введи описание задачи.";
                return;
            }

            if (string.IsNullOrWhiteSpace(taskTime))
            {
                lblMessage.Text = "Выбери время выполнения задачи.";
                return;
            }

            int newId = Tasks.Count == 0 ? 1 : Tasks.Max(task => task.Id) + 1;

            PlannerTask newTask = new PlannerTask
            {
                Id = newId,
                Day = ddlDay.SelectedValue,
                Time = taskTime,
                Description = description,
                IsDone = false
            };

            Tasks.Add(newTask);
            txtDescription.Text = "";
            lblMessage.Text = "Задача успешно добавлена!";
            BindTasks();
        }

        // Событие обрабатывает кнопки «Готово/Вернуть» и «Удалить» внутри GridView.
        protected void gvTasks_RowCommand(object sender, System.Web.UI.WebControls.GridViewCommandEventArgs e)
        {
            int taskId = Convert.ToInt32(e.CommandArgument);
            PlannerTask selectedTask = Tasks.FirstOrDefault(task => task.Id == taskId);

            if (selectedTask == null)
            {
                return;
            }

            if (e.CommandName == "Toggle")
            {
                selectedTask.IsDone = !selectedTask.IsDone;
            }
            else if (e.CommandName == "RemoveTask")
            {
                Tasks.Remove(selectedTask);
            }

            BindTasks();
        }
    }
}
