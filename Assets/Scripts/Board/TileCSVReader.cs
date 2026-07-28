using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Text.RegularExpressions;

public class TileCSVReader : MonoBehaviour
{
    public static TileCSVReader Instance { get; private set; }
    public List<Game.Board.TilesData> tilesdata;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        LoadCSV();
    }

    private void LoadCSV()
    {
        TextAsset csvAsset = Resources.Load<TextAsset>("Form/TileSheetForm");

        if (csvAsset == null)
            return;

        tilesdata = ParseCSV(csvAsset.text);
        Debug.Log($"[TileCSVReader] Loaded {tilesdata.Count} tiles from CSV.");
    }


    List<Game.Board.TilesData> ParseCSV(string csv)
    {
        List<Game.Board.TilesData> result = new List<Game.Board.TilesData>();
        var lines = csv.Split(new[] { '\r', '\n' }, System.StringSplitOptions.RemoveEmptyEntries);

        for (int i = 1; i < lines.Length; i++) 
        {
            string line = lines[i];
            string pattern = @",(?=(?:[^""]*""[^""]*"")*(?![^""]*""))";
            string[] parts = Regex.Split(line, pattern);

            // remove outer quotes and whitespace
            for (int j = 0; j < parts.Length; j++)
                parts[j] = parts[j].Trim().Trim('\"');

            // Make sure have enough fields
            if (parts.Length < 14) continue;

            //Match CSV sheet with data
            Game.Board.TilesData tile = new Game.Board.TilesData
            {
                Number = TryParseInt(parts[0]),
                TileColor = HexToColor(parts[1]),
                TileName = parts[2],
                BuyingPrice = TryParseInt(parts[3]),
                Rent = TryParseInt(parts[4]),
                RentWithSet = TryParseInt(parts[5]),
                NumRequiredForSet = TryParseInt(parts[6]),
                SellingPrice = TryParseInt(parts[7]),
                Description = parts[8],
                ColorGroup=parts[9],
                PowerupString = parts[10],
                Powerup = ParsePowerUp(parts[10]),
                EffectOfPowerup = parts[11],
                Duration = TryParseInt(parts[12]),
                DurationWithSet = TryParseInt(parts[13]),
                RouteNumber= TryParseInt(parts[14])
            };
            result.Add(tile);
        }
        return result;
    }

    int TryParseInt(string value)
    {
        int.TryParse(value, out int result);
        return result;
    }

    PowerUpType ParsePowerUp(string value)
    {
        if (System.Enum.TryParse<PowerUpType>(CleanEnum(value), true, out var result))
            return result;
        return PowerUpType.SpeedBoostI; // fallback
    }

    string CleanEnum(string raw)
    {
        return raw.Replace("¡¯", "").Replace("'", "").Replace("-", "").Replace(" ", "");
    }

    Color HexToColor(string hex)
    {
        if (string.IsNullOrEmpty(hex)) return Color.white;
        if (!hex.StartsWith("#")) hex = "#" + hex;

        if (ColorUtility.TryParseHtmlString(hex, out Color color)) return color;
        return Color.magenta;
    }
}
