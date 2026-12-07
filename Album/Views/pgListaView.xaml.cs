using Album.Models;
using Album.Controllers;

namespace Album.Views;

public partial class pgListaView : ContentPage
{
    FigurinhaController _controller;

    public pgListaView()
    {
        InitializeComponent();
        _controller = new FigurinhaController();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        AtualizarLista();
    }

    void AtualizarLista()
    {
        var lista = _controller.GetAll();

        if (!string.IsNullOrEmpty(txtBusca.Text))
            lista = lista.Where(x => x.NomeJogador.ToLower().Contains(txtBusca.Text.ToLower())).ToList();

        if (swFiltroObtido.IsToggled)
            lista = lista.Where(x => x.Obtido == true).ToList();

        if (swFiltroDesejado.IsToggled)
            lista = lista.Where(x => x.Desejado == true).ToList();

        lsvRegistros.ItemsSource = lista;
    }

    private void Filtro_Alterado(object sender, EventArgs e)
    {
        AtualizarLista();
    }

    private async void tapCheck_Tapped(object sender, TappedEventArgs e)
    {
        var f = (Figurinha)e.Parameter;
        f.Obtido = !f.Obtido;

        if (_controller.Update(f))
        {
            AtualizarLista();

            string mensagem = f.Obtido ? "Figurinha marcada como OBTIDA!" : "Figurinha removida das obtidas.";
            await DisplayAlert("Status Atualizado", mensagem, "OK");
        }
    }

    private async void tapCoracao_Tapped(object sender, TappedEventArgs e)
    {
        var f = (Figurinha)e.Parameter;
        f.Desejado = !f.Desejado;

        if (_controller.Update(f))
        {
            AtualizarLista();

            string mensagem = f.Desejado ? "Adicionada à sua LISTA DE DESEJOS!" : "Removida da lista de desejos.";
            await DisplayAlert("Status Atualizado", mensagem, "OK");
        }
    }

    private async void tapDeletar_Tapped(object sender, TappedEventArgs e)
    {
        var f = (Figurinha)e.Parameter;
        bool resposta = await DisplayAlert("Atenção", "Deseja excluir definitivamente o registro?", "Sim", "Não");
        if (resposta)
        {
            if (_controller.Delete(f)) { AtualizarLista(); }
        }
    }

    private void tapVisualizar_Tapped(object sender, TappedEventArgs e)
    {
        var f = (Figurinha)e.Parameter;
        Application.Current.MainPage.Navigation.PushAsync(new pgVisualizarFigurinhaView(f));
    }
}