namespace SaxoniaTechClean;

public partial class ChatPage : ContentPage
{
    public ChatPage()
    {
        InitializeComponent();
    }

    private async void OnSendClicked(object sender, EventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(MessageEntry.Text))
        {
            await DisplayAlert(
                "Mensagem enviada",
                $"Você digitou: {MessageEntry.Text}",
                "OK");

            MessageEntry.Text = string.Empty;
        }
    }
}