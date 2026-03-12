using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using demoPodGot.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace demoPodGot;

public partial class AgentWindow : Window
{

    public AgentWindow()
    {
        InitializeComponent();
    }

    public AgentWindow(Agent agent)
    {
        InitializeComponent();
        GetAgent();
    }

    public void GetAgent()
    {
        var ctx = new SchetinkinContext();
        var agent = ctx.Agents.Include(x => x.Agenttype).ToList();

        if (SearchBox.Text != null)
        {
            agent = agent.Where(x => x.Login.ToLower().Contains(SearchBox.Text.ToLower())).ToList();
        }

        switch (SortBox.SelectedIndex)
        {
            case 0:
                agent = agent.OrderBy(x => x.Login).ToList();
                break;
            case 1:
                agent = agent.OrderByDescending(x => x.Login).ToList(); break;
        }

        agentList.ItemsSource = agent;

    }

    private void SearchBox_KeyUp(object? sender, Avalonia.Input.KeyEventArgs e)
    {
        GetAgent();
    }

    private void SortBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        GetAgent();
    }
}