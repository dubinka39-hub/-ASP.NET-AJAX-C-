<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="WeekPlanner.Default" %>
<!DOCTYPE html>
<html lang="ru">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Мой планировщик недели</title>
    <style>
        * { box-sizing: border-box; }
        body { margin: 0; font-family: Arial, sans-serif; background: linear-gradient(135deg, #eef2ff, #f8fafc); color: #24304a; }
        .page { width: 92%; max-width: 1000px; margin: 42px auto; }
        .hero { padding: 28px; border-radius: 22px; background: linear-gradient(120deg, #4f46e5, #7c3aed); color: white; box-shadow: 0 12px 30px rgba(79, 70, 229, .2); }
        .hero h1 { margin: 0 0 8px; font-size: 30px; }
        .hero p { margin: 0; opacity: .9; }
        .panel { margin-top: 22px; padding: 24px; border-radius: 18px; background: white; box-shadow: 0 8px 26px rgba(36, 48, 74, .08); }
        .panel h2 { margin: 0 0 18px; font-size: 21px; }
        .form-grid { display: grid; grid-template-columns: 1fr 1fr 2fr auto; gap: 14px; align-items: end; }
        .field label { display: block; margin-bottom: 7px; font-size: 13px; font-weight: bold; color: #59647a; }
        .input { width: 100%; min-height: 42px; padding: 10px 12px; border: 1px solid #d9deea; border-radius: 10px; font-size: 14px; background: white; }
        .input:focus { outline: 2px solid #c7d2fe; border-color: #6366f1; }
        .button { min-height: 42px; padding: 0 17px; border: 0; border-radius: 10px; background: #4f46e5; color: white; font-weight: bold; cursor: pointer; }
        .button:hover { background: #4338ca; }
        .message { display: block; min-height: 22px; margin-top: 12px; color: #4f46e5; font-size: 14px; }
        .summary { margin: 18px 0 12px; padding: 12px 15px; border-radius: 10px; background: #f1f5ff; color: #3949ab; font-weight: bold; }
        .task-table { width: 100%; border-collapse: collapse; }
        .task-table th { padding: 13px 10px; text-align: left; color: #69758b; font-size: 12px; text-transform: uppercase; border-bottom: 1px solid #e8ebf2; }
        .task-table td { padding: 14px 10px; border-bottom: 1px solid #eef0f5; font-size: 14px; }
        .status { display: inline-block; padding: 6px 10px; border-radius: 20px; font-size: 12px; font-weight: bold; }
        .done { background: #dcfce7; color: #166534; }
        .pending { background: #fef3c7; color: #92400e; }
        .action-link { margin-right: 12px; color: #4f46e5; font-weight: bold; text-decoration: none; }
        .delete-link { color: #dc2626; }
        @media (max-width: 760px) { .form-grid { grid-template-columns: 1fr 1fr; } .form-grid .wide { grid-column: 1 / -1; } .hero h1 { font-size: 25px; } }
        @media (max-width: 480px) { .page { width: 94%; margin: 18px auto; } .panel, .hero { padding: 18px; } .form-grid { grid-template-columns: 1fr; } .form-grid .wide { grid-column: auto; } }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server" />

        <main class="page">
            <section class="hero">
                <h1>Планировщик дня и недели</h1>
                <p>Записывай дела, распределяй их по дням и отмечай выполненные задачи.</p>
            </section>

            <asp:UpdatePanel ID="upPlanner" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <section class="panel">
                        <h2>Добавить новую задачу</h2>
                        <div class="form-grid">
                            <div class="field">
                                <label for="ddlDay">День недели</label>
                                <asp:DropDownList ID="ddlDay" runat="server" CssClass="input" AutoPostBack="true" OnSelectedIndexChanged="ddlDay_SelectedIndexChanged">
                                    <asp:ListItem Value="Понедельник" Selected="True">Понедельник</asp:ListItem>
                                    <asp:ListItem Value="Вторник">Вторник</asp:ListItem>
                                    <asp:ListItem Value="Среда">Среда</asp:ListItem>
                                    <asp:ListItem Value="Четверг">Четверг</asp:ListItem>
                                    <asp:ListItem Value="Пятница">Пятница</asp:ListItem>
                                    <asp:ListItem Value="Суббота">Суббота</asp:ListItem>
                                    <asp:ListItem Value="Воскресенье">Воскресенье</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="field">
                                <label for="txtTime">Время</label>
                                <asp:TextBox ID="txtTime" runat="server" TextMode="Time" CssClass="input" />
                            </div>
                            <div class="field wide">
                                <label for="txtDescription">Что нужно сделать?</label>
                                <asp:TextBox ID="txtDescription" runat="server" CssClass="input" MaxLength="120" placeholder="Например: подготовиться к экзамену" />
                            </div>
                            <div class="field wide">
                                <asp:Button ID="btnAdd" runat="server" Text="+ Добавить" CssClass="button" OnClick="btnAdd_Click" />
                            </div>
                        </div>
                        <asp:Label ID="lblMessage" runat="server" CssClass="message" />
                    </section>

                    <section class="panel">
                        <h2>Мои задачи</h2>
                        <asp:Label ID="lblSummary" runat="server" CssClass="summary" />
                        <asp:GridView ID="gvTasks" runat="server" CssClass="task-table" AutoGenerateColumns="False" GridLines="None" OnRowCommand="gvTasks_RowCommand" EmptyDataText="На этот день пока нет задач. Добавь первую!">
                            <Columns>
                                <asp:BoundField DataField="Time" HeaderText="Время" />
                                <asp:BoundField DataField="Description" HeaderText="Задача" />
                                <asp:TemplateField HeaderText="Статус">
                                    <ItemTemplate>
                                        <asp:Label ID="lblStatus" runat="server"
                                            Text='<%# Convert.ToBoolean(Eval("IsDone")) ? "Выполнено" : "Запланировано" %>'
                                            CssClass='<%# Convert.ToBoolean(Eval("IsDone")) ? "status done" : "status pending" %>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Действия">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnToggle" runat="server" CssClass="action-link"
                                            Text='<%# Convert.ToBoolean(Eval("IsDone")) ? "Вернуть" : "Готово" %>'
                                            CommandName="Toggle" CommandArgument='<%# Eval("Id") %>' CausesValidation="false" />
                                        <asp:LinkButton ID="btnDelete" runat="server" CssClass="action-link delete-link"
                                            Text="Удалить" CommandName="RemoveTask" CommandArgument='<%# Eval("Id") %>'
                                            CausesValidation="false" OnClientClick="return confirm('Удалить эту задачу?');" />
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </section>
                </ContentTemplate>
            </asp:UpdatePanel>
        </main>
    </form>
</body>
</html>
