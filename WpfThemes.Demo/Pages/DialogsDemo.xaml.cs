using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using WpfThemes.Controls;
using WpfThemes.Controls.Dialogs;

namespace WpfThemes.Demo.Pages
{
    [Demo("Showcase", "Dialogs", order: 4)]
    public partial class DialogsDemo : UserControl
    {
        public DialogsDemo() { InitializeComponent(); }

        private ThemedWindow Host => Window.GetWindow(this) as ThemedWindow;

        private async void Message_Click(object sender, RoutedEventArgs e)
        {
            if (Host == null) return;
            await Host.ShowMessageAsync("Heads up", "This is a themed message dialog.");
            Output.Text = "MessageDialog closed.";
        }

        private async void Input_Click(object sender, RoutedEventArgs e)
        {
            if (Host == null) return;
            var result = await Host.ShowInputAsync("Your name", "What should we call you?");
            Output.Text = "Input: " + (result ?? "<cancelled>");
        }

        private async void Confirm_Click(object sender, RoutedEventArgs e)
        {
            if (Host == null) return;
            var r = await Host.ShowMessageAsync("Confirm", "Delete all the things?", MessageDialogStyle.AffirmativeAndNegative);
            Output.Text = "Confirm: " + r;
        }

        private async void Progress_Click(object sender, RoutedEventArgs e)
        {
            if (Host == null) return;
            var ctl = await Host.ShowProgressAsync("Working…", "Doing important work.", isCancelable: true);
            try
            {
                for (int i = 0; i <= 100 && !ctl.IsCanceled; i += 5)
                {
                    ctl.SetProgress(i / 100.0);
                    ctl.SetMessage($"Step {i}/100");
                    await Task.Delay(80);
                }
            }
            finally { await ctl.CloseAsync(); }
            Output.Text = ctl.IsCanceled ? "Progress: cancelled" : "Progress: done";
        }
    }
}
