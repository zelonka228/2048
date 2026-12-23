namespace Game2048;

public enum Direction { Up, Down, Left, Right }

public sealed class Game
{
    public int[] Cells { get; set; } = new int[16];
    public int Score { get; set; }

    public static Game Start()
    {
        var game = new Game();
        game.AddTile();
        game.AddTile();
        return game;
    }

    internal List<(int From, int To)> Moves { get; } = new();
    internal int NewTile { get; private set; }

    private void AddTile()
    {
        var free = Enumerable.Range(0, 16).Where(i => Cells[i] == 0).ToArray();
        NewTile = free[Random.Shared.Next(free.Length)];
        Cells[NewTile] = Random.Shared.Next(10) == 0 ? 4 : 2;
    }

    // Кожен рядок або стовпець читаємо від краю, до якого рухаються плитки.
    private static int Index(Direction direction, int line, int offset) => direction switch
    {
        Direction.Left => line * 4 + offset,
        Direction.Right => line * 4 + 3 - offset,
        Direction.Up => offset * 4 + line,
        Direction.Down => (3 - offset) * 4 + line,
        _ => throw new ArgumentOutOfRangeException(nameof(direction))
    };

    public bool Move(Direction direction)
    {
        if (!Slide(direction)) return false;
        AddTile();
        return true;
    }

    internal bool Slide(Direction direction)
    {
        Moves.Clear();
        for (int line = 0; line < 4; line++)
        {
            int next = 0;
            int previous = -1;
            for (int i = 0; i < 4; i++)
            {
                int from = Index(direction, line, i);
                int value = Cells[from];
                if (value == 0) continue;
                Cells[from] = 0;

                if (previous >= 0 && Cells[previous] == value)
                {
                    Cells[previous] *= 2;
                    Score += Cells[previous];
                    Moves.Add((from, previous));
                    previous = -1; // Об’єднану плитку вдруге не зливаємо.
                }
                else
                {
                    previous = Index(direction, line, next++);
                    Cells[previous] = value;
                    Moves.Add((from, previous));
                }
            }
        }
        return Moves.Any(move => move.From != move.To);
    }

    public bool IsOver()
    {
        for (int i = 0; i < 16; i++)
        {
            if (Cells[i] == 0 ||
                (i % 4 < 3 && Cells[i] == Cells[i + 1]) ||
                (i < 12 && Cells[i] == Cells[i + 4])) return false;
        }
        return true;
    }
}

