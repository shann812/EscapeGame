namespace EscapeRun
{
    public partial class BadEndForm : Form
    {
        public BadEndForm()
        {
            InitializeComponent();
            LoadPlayerComputerName();
            LoadTodayDate();
        }

        private void LoadPlayerComputerName()
        {
            string computerName = Environment.UserName;
            NameLabel.Text = computerName;
        }


        private void LoadTodayDate()
        {
            var today = DateTime.Now;
            var date = today.ToString("yyyy-MM-dd").Split('-');

            var day = date[2];
            var month = GetMonthNameByHisNumber(date[1]);
            var year = date[0].Substring(2);

            DayLabel.Text = day;
            MonthLabel.Text = month;
            YearLabel.Text = year;
        }

        private string GetMonthNameByHisNumber(string numberOfMonth)
        {
            var monthsNames = new Dictionary<string, string>()
            {
                { "01", "січня" },
                { "02", "лютого" },
                { "03", "березня" },
                { "04", "квітня" },
                { "05", "травня" },
                { "06", "червня" },
                { "07", "липня" },
                { "08", "серпня" },
                { "09", "вересня" },
                { "10", "жовтня" },
                { "11", "листопада" },
                { "12", "грудня" }
            };

            return monthsNames[numberOfMonth];
        }

        private void ExitButton_Click(object sender, EventArgs e)
            => Application.Exit();

        private void PlayAgainButton_Click(object sender, EventArgs e)
            => Application.Restart();
    }
}
