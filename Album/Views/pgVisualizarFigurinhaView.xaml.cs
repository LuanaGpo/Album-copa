using Album.Models;
using Album.Controllers;

namespace Album.Views;

public partial class pgVisualizarFigurinhaView : ContentPage
{
    Figurinha _figurinha;
    FigurinhaController _controller;

    public pgVisualizarFigurinhaView(Figurinha figurinha)
    {
        InitializeComponent();

        _figurinha = figurinha;
        _controller = new FigurinhaController();

        lblNome.Text = _figurinha.NomeJogador;
        lblSelecao.Text = _figurinha.Selecao;
        lblTipo.Text = _figurinha.TipoFigurinha;
        imgCadastro.Source = _figurinha.DirImagem;

        swObtido.IsToggled = _figurinha.Obtido;
        swDesejado.IsToggled = _figurinha.Desejado;
    }

    private async void btnSalvarAlteracoes_Clicked(object sender, EventArgs e)
    {
        _figurinha.Obtido = swObtido.IsToggled;
        _figurinha.Desejado = swDesejado.IsToggled;

        if (_controller.Update(_figurinha))
        {
            await DisplayAlert("Sucesso", "Status da figurinha atualizado com sucesso!", "OK");
            await Navigation.PopAsync();
        }
        else
        {
            await DisplayAlert("Erro", "Não foi possível atualizar o status.", "OK");
        }
    }

    private async void btnExcluir_Clicked(object sender, EventArgs e)
    {
        bool resposta = await DisplayAlert("Confirmação", "Deseja mesmo excluir esta figurinha?", "Sim", "Não");
        if (resposta)
        {
            if (_controller.Delete(_figurinha))
            {
                await DisplayAlert("Sucesso", "Figurinha removida do seu álbum!", "OK");
                await Navigation.PopAsync();
            }
        }
    }
}