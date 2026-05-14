namespace SaxoniaTechClean;

public partial class MainPage : ContentPage
{
    private bool _isMenuOpen = true; // Menu começa aberto

    public MainPage()
    {
        InitializeComponent();
    }

    // ==================== CONTROLE DO MENU ====================

    // Abrir/fechar menu
    private void OnToggleMenuClicked(object sender, EventArgs e)
    {
        var grid = (Grid)Content;
        var menuGrid = (Grid)grid.Children[1];
        
        if (_isMenuOpen)
        {
            menuGrid.ColumnDefinitions[0].Width = 0; // Esconde menu
            _isMenuOpen = false;
        }
        else
        {
            menuGrid.ColumnDefinitions[0].Width = 250; // Mostra menu
            _isMenuOpen = true;
        }
    }

    // ==================== AÇÕES DO MENU LATERAL ====================

    private async void OnHomeClicked(object sender, EventArgs e)
    {
        await DisplayAlert("Início", "Você está na página inicial da SAXONIA TECH", "OK");
    }

    private async void OnServicesMenuClicked(object sender, EventArgs e)
    {
        string services = "NOSSOS SERVIÇOS\n\n" +
                         "• Consultoria DBA\n" +
                         "• Desenvolvimento Full Stack\n" +
                         "• Otimização de Banco de Dados\n" +
                         "• Migração de Dados\n" +
                         "• Monitoramento 24/7\n" +
                         "• Suporte Técnico Especializado";
        
        await DisplayAlert("Serviços SAXONIA TECH", services, "Fechar");
    }

    private async void OnDatabaseClicked(object sender, EventArgs e)
    {
        string databases = "BANCOS DE DADOS SUPORTADOS\n\n" +
                          "• Oracle Database\n" +
                          "• Microsoft SQL Server\n" +
                          "• PostgreSQL\n" +
                          "• MySQL / MariaDB\n" +
                          "• MongoDB\n" +
                          "• Redis\n" +
                          "• Elasticsearch";
        
        await DisplayAlert("Banco de Dados", databases, "OK");
    }

    private async void OnContactMenuClicked(object sender, EventArgs e)
    {
        string contact = "CONTATO\n\n" +
                        "📞 (11) 99999-9999\n" +
                        "📧 contato@saxoniatech.com.br\n" +
                        "💻 www.saxoniatech.com.br\n\n" +
                        "📱 WhatsApp: (11) 98888-8888\n" +
                        "⏰ Segunda a Sexta, 9h às 18h";
        
        await DisplayAlert("Falar com Especialista", contact, "Fechar");
    }

    private async void OnAboutClicked(object sender, EventArgs e)
    {
        string about = "SAXONIA TECH\n\n" +
                      "Consultoria DBA e Desenvolvimento\n" +
                      "Transformando dados em resultados desde 2026\n\n" +
                      "Especialistas em banco de dados e\n" +
                      "desenvolvimento full stack de alta performance";
        
        await DisplayAlert("Sobre", about, "OK");
    }

    // ==================== AÇÕES DOS BOTÕES PRINCIPAIS ====================

    private async void OnServicesClicked(object sender, EventArgs e)
    {
        string services = "NOSSOS SERVIÇOS\n\n" +
                         "🛢️ Consultoria DBA\n" +
                         "💻 Desenvolvimento Full Stack\n" +
                         "⚡ Otimização de Banco de Dados\n" +
                         "🔄 Migração de Dados\n" +
                         "📊 Monitoramento 24/7\n" +
                         "🛡️ Suporte Técnico Especializado";

        await DisplayAlert("Serviços SAXONIA TECH", services, "Fechar");
    }

    private async void OnContactClicked(object sender, EventArgs e)
    {
        string contact = "📞 CONTATO\n\n" +
                        "Telefone: (11) 99999-9999\n" +
                        "WhatsApp: (11) 98888-8888\n" +
                        "Email: contato@saxoniatech.com.br\n" +
                        "Website: www.saxoniatech.com.br\n\n" +
                        "⏰ Horário: Segunda a Sexta, 9h às 18h\n\n" +
                        "📍 São Paulo - SP";

        await DisplayAlert("Falar com Especialista", contact, "Fechar");
    }

    // ==================== AÇÃO DO BOTÃO CHAT ====================

    // private async void OnChatClicked(object sender, EventArgs e)
    // {
    //     string chatMessage = "💬 ATENDIMENTO ONLINE\n\n" +
    //                         "Olá! Bem-vindo ao canal de atendimento da SAXONIA TECH.\n\n" +
    //                         "Como podemos ajudar você hoje?\n\n" +
    //                         "Opções disponíveis:\n" +
    //                         "1️⃣ - Consultoria DBA\n" +
    //                         "2️⃣ - Desenvolvimento\n" +
    //                         "3️⃣ - Suporte Técnico\n" +
    //                         "4️⃣ - Orçamento\n" +
    //                         "5️⃣ - Falar com especialista\n\n" +
    //                         "⏰ Horário de atendimento:\n" +
    //                         "Segunda a Sexta: 9h às 18h\n\n" +
    //                         "📱 WhatsApp: (11) 98888-8888\n" +
    //                         "📧 Email: contato@saxoniatech.com.br\n\n" +
    //                         "💬 Em breve um especialista responderá!";
    
    //     await DisplayAlert("Chat Online", chatMessage, "Iniciar Conversa");
    // }
    private async void OnChatClicked(object sender, EventArgs e)
{
    await Navigation.PushAsync(new ChatPage());
}

    private void OnExitClicked(object sender, EventArgs e)
    {
        Application.Current.Quit();
    }
}