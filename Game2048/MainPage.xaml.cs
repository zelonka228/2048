using System.Text.Json;
using Microsoft.Maui.Controls.Shapes;

namespace Game2048;

public partial class MainPage : ContentPage
{
    private const string SaveKey = "game2048";
    private readonly Label[] labels = new Label[16];
    private readonly Border[] tiles = new Border[16];
    private bool animating;
    private Direction? pending;
    private Game game = Game.Start();

    public MainPage()
    {
        InitializeComponent();
#if WINDOWS
        Loaded += AttachKeyboard;
        Unloaded += DetachKeyboard;
#endif
        Resume.IsVisible = Preferences.Default.ContainsKey(SaveKey);
        for (int i = 0; i < 16; i++)
        {
            labels[i] = new Label
            {
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center,
                FontAttributes = FontAttributes.Bold,
                TextColor = Color.FromArgb("#10252D")
            };
            Board.Add(new Border
            {
                StrokeThickness = 0,
                BackgroundColor = Color.FromArgb("#304C56"),
                StrokeShape = new RoundRectangle { CornerRadius = 10 }
            }, i % 4, i / 4);
            tiles[i] = new Border
            {
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = 10 },
                Content = labels[i]
            };
            Board.Add(tiles[i], i % 4, i / 4);
        }
        Render();
    }

    private void FitBoard(object? sender, EventArgs e)
    {
        // Залишаємо місце для рахунку, меню, підказки й кнопок руху.
        if (sender is ScrollView view && view.Height > 0)
            BoardFrame.MaximumWidthRequest = Math.Clamp(view.Height - 370, 240, 404);
    }

    private void ResizeBoard(object? sender, EventArgs e)
    {
        if (Board.Width > 0 && Board.HeightRequest != Board.Width)
        {
            Board.HeightRequest = Board.Width;
            Render();
        }
    }

    private void Render()
    {
        Score.Text = game.Score.ToString();
        for (int i = 0; i < 16; i++)
        {
            int value = game.Cells[i];
            var label = labels[i];
            label.Text = value == 0 ? "" : value.ToString();
            label.FontSize = Math.Clamp(Board.Width / (value >= 1024 ? 14 : 10), 16, 36);
            tiles[i].BackgroundColor = Color.FromArgb(value switch
            {
                0 => "#00000000", 2 => "#E4F5ED", 4 => "#B2EFDE", 8 => "#77DCC9",
                16 => "#68CDE3", 32 => "#A4BCFF", 64 => "#CDB1FA", 128 => "#FFB3CA",
                256 => "#FF9484", 512 => "#FFAE65", 1024 => "#FFD27D", _ => "#FFEA60"
            });
        }
        Status.Text = game.IsOver() ? "Ходів більше немає. Натисніть «Старт»."
            : game.Cells.Max() >= 2048 ? "Ви зібрали 2048! Можна грати далі."
            : "Об’єднуйте однакові числа до 2048";
    }

    private void MoveTiles(object? sender, EventArgs e)
    {
        if (sender is not Button button) return;
        if (Enum.TryParse<Direction>(button.CommandParameter?.ToString(), out var direction))
            Play(direction);
    }

    private async void Play(Direction direction)
    {
        pending = direction;
        if (animating) return;
        animating = true;
        try
        {
            while (pending is Direction next)
            {
                pending = null;
                var current = game;
                if (!current.Move(next)) continue;

                var slides = new List<Task>();
                foreach (var (from, to) in current.Moves)
                {
                    if (from == to) continue;
                    var tile = tiles[from];
                    tile.ZIndex = 1;
                    slides.Add(tile.TranslateToAsync(tiles[to].X - tile.X,
                        tiles[to].Y - tile.Y, 115, Easing.CubicOut));
                }
                await Task.WhenAll(slides);
                foreach (var tile in tiles)
                {
                    tile.TranslationX = tile.TranslationY = 0;
                    tile.ZIndex = 0;
                }
                Render();
                if (current != game) continue;

                var effects = new List<Task> { Pop(tiles[current.NewTile], 0.45) };
                foreach (var group in current.Moves.GroupBy(move => move.To))
                    if (group.Count() == 2) effects.Add(Pop(tiles[group.Key], 1.14));
                await Task.WhenAll(effects);
            }
        }
        finally { animating = false; }
    }

    private static Task Pop(Border tile, double scale)
    {
        tile.Scale = scale;
        return tile.ScaleToAsync(1, 95, Easing.CubicOut);
    }

    private void StartGame(object? sender, EventArgs e)
    {
        pending = null;
        game = Game.Start();
        Render();
    }

    private void SaveGame(object? sender, EventArgs e)
    {
        Preferences.Default.Set(SaveKey, JsonSerializer.Serialize(game));
        Resume.IsVisible = true;
        Status.Text = "Гру збережено";
    }

    private void LoadGame(object? sender, EventArgs e)
    {
        try
        {
            var saved = JsonSerializer.Deserialize<Game>(Preferences.Default.Get(SaveKey, ""));
            if (saved?.Cells is { Length: 16 })
            {
                pending = null;
                game = saved;
                Render();
                return;
            }
        }
        catch (JsonException) { }
        Status.Text = "Не вдалося відкрити збереження";
    }

    private void ExitGame(object? sender, EventArgs e) => Application.Current?.Quit();
}



