using Avalonia.Controls;
using demoPodGot.Models;
using System.Linq;

namespace demoPodGot
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var ctx = new SchetinkinContext();
            var agent = ctx.Agents.FirstOrDefault(x=>x.Login == LoginBox.Text  && x.Password == PasswordBox.Text);
            if (agent !=null)
            {
                AgentWindow agentWindow = new AgentWindow(agent);
                agentWindow.Show();
                this.Close();
            }
        }
    }
}