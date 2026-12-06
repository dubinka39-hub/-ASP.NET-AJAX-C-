namespace WeekPlanner
{
    // Класс описывает одну задачу в расписании.
    [System.Serializable]
    public class PlannerTask
    {
        public int Id { get; set; }
        public string Day { get; set; }
        public string Time { get; set; }
        public string Description { get; set; }
        public bool IsDone { get; set; }
    }
}
