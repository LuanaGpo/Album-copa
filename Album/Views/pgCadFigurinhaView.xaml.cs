using Album.Models;
using Album.Controllers;

namespace Album.Views;

public partial class pgCadFigurinhaView : ContentPage
{
    string _caminhoFoto = "";
    FigurinhaController _controller;

    public pgCadFigurinhaView()
    {
        InitializeComponent();
        _controller = new FigurinhaController();
    }

    private async void btnFoto_Clicked(object sender, EventArgs e)
    {
        var foto = await MediaPicker.Default.PickPhotoAsync();
        if (foto != null)
        {
            _caminhoFoto = foto.FullPath;
            imgPreview.Source = ImageSource.FromFile(_caminhoFoto);
        }
    }

    private async void btnSalvar_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNome.Text) ||
            string.IsNullOrWhiteSpace(txtSelecao.Text) ||
            pckTipo.SelectedIndex == -1 ||
            string.IsNullOrEmpty(_caminhoFoto))
        {
            await DisplayAlert("Erro", "Todos os campos com * são obrigatórios!", "OK");
            return;
        }

        var novaFigurinha = new Figurinha
        {
            NomeJogador = txtNome.Text,
            Selecao = txtSelecao.Text,
            TipoFigurinha = pckTipo.SelectedItem.ToString(),
            Obtido = swObtido.IsToggled,
            Desejado = swDesejado.IsToggled,
            DirImagem = _caminhoFoto
        };

        if (_controller.Insert(novaFigurinha))
        {
            await DisplayAlert("Sucesso", "Figurinha salva com sucesso!", "OK");
            await Navigation.PopAsync();
        }
        else
        {
            await DisplayAlert("Erro", "Erro ao salvar.", "OK");
        }
    }
}