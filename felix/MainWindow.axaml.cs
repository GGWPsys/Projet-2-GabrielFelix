using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Net.Http;
using System.Text.Json;

namespace felix;

public partial class MainWindow : Window
{
    private ObservableCollection<string> _deckCards = new();
    private static readonly HttpClient _client = new HttpClient();

    public MainWindow()
    {
        InitializeComponent();
        _client.DefaultRequestHeaders.Add("User-Agent", "FelixMagicApp");
        DeckList.ItemsSource = _deckCards;
    }

    private async void OnSearchClick(object sender, RoutedEventArgs e)
    {
        string name = SearchInput.Text;
        if (string.IsNullOrEmpty(name)) return;

        try {
            string url = $"https://api.scryfall.com/cards/named?fuzzy={name}";
            string response = await _client.GetStringAsync(url);
            var card = JsonSerializer.Deserialize<MagicCard>(response, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            
            ResultList.Items.Clear();
            if (card != null) ResultList.Items.Add(card.Name);
        } catch {
            ResultList.Items.Clear();
            ResultList.Items.Add("Non trouvé");
        }
    }

    private async void OnResultSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ResultList.SelectedItem == null) return;
        try {
            string name = ResultList.SelectedItem.ToString();
            string url = $"https://api.scryfall.com/cards/named?fuzzy={name}";
            string response = await _client.GetStringAsync(url);
            var card = JsonSerializer.Deserialize<MagicCard>(response, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            
            if (card?.Image_Uris?.Normal != null) {
                var imageData = await _client.GetByteArrayAsync(card.Image_Uris.Normal);
                using var ms = new MemoryStream(imageData);
                CardPreview.Source = new Avalonia.Media.Imaging.Bitmap(ms);
            }
        } catch { }
    }

    private void OnAddToDeckClick(object sender, RoutedEventArgs e)
    {
        if (ResultList.SelectedItem != null) _deckCards.Add(ResultList.SelectedItem.ToString());
    }

    private void OnRemoveClick(object sender, RoutedEventArgs e)
    {
        if (DeckList.SelectedItem != null) _deckCards.Remove(DeckList.SelectedItem.ToString());
    }

    private void OnSaveClick(object sender, RoutedEventArgs e)
    {
        string json = JsonSerializer.Serialize(_deckCards);
        File.WriteAllText("mon_deck.json", json);
    }

    private void OnLoadClick(object sender, RoutedEventArgs e)
    {
        if (File.Exists("mon_deck.json")) {
            string json = File.ReadAllText("mon_deck.json");
            var loaded = JsonSerializer.Deserialize<ObservableCollection<string>>(json);
            if (loaded != null) {
                _deckCards.Clear();
                foreach (var c in loaded) _deckCards.Add(c);
            }
        }
    }
}