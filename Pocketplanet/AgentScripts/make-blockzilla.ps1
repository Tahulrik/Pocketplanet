$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
Add-Type -TypeDefinition @'
using System;

public static class MonsterLight
{
    static bool Skin(int rgb, int skin)
    {
        return Math.Abs((rgb & 255) - (skin & 255)) <= 3
            && Math.Abs((rgb >> 8 & 255) - (skin >> 8 & 255)) <= 3
            && Math.Abs((rgb >> 16) - (skin >> 16)) <= 3;
    }

    static int Light(int x, int y)
    {
        if (x >= 955)
            return y < 900 ? 14 : x > 1170 || y > 1510 ? -16 : -6;
        if (y < 186 || x < 60 && y < 584)
            return 31;
        if (x >= 884 || y >= 875 && y < 940)
            return -19;
        if (y < 600)
        {
            if (y < 222 && (x < 335 || x > 655 && x < 795))
                return 16;
            if (y < 291 && x >= 106 && x < 230)
                return 10;
            if (x >= 795 || (x >= 710 && y >= 510) || (x >= 650 && y >= 560))
                return -10;
            if (y > 500 && x >= 82 && x < 194)
                return 12;
        }
        if (y > 935)
            return x < 100 ? 14 : x > 780 || y > 1530 ? -12 : -5;
        return 2;
    }

    public static void Shade(byte[] pixels, int width, int height, int skin, int leg)
    {
        for (int y = 0; y < height; ++y)
        for (int x = 0; x < width; ++x)
        {
            int i = 4 * (y * width + x);
            if (pixels[i+3] == 0) continue;
            int rgb = pixels[i] | pixels[i+1] << 8 | pixels[i+2] << 16;
            int change;
            if (Skin(rgb, skin) && !(skin == 0x433f38 && y > 1020 && x > 270 && x < 715))
                change = Light(x,y);
            else if (Skin(rgb, leg) && y >= 940)
                change = y < 1050 || y >= 1300 && y < 1380 ? 20 : x % 680 > 235 ? -9 : 0;
            else if (rgb == 0x0076b7 || rgb == 0x4b8db4 || rgb == 0x005384)
                change = x < 956 ? (x < 490 ? 36 : -12) : (x % 60 < 25 ? 26 : 0);
            else continue;
            for (int c = 0; c < 3; ++c)
            {
                int shift = change + (c == 0 ? Math.Abs(change) / 3 : c == 1 ? change / 8 : 0);
                pixels[i+c] = (byte)Math.Max(0, Math.Min(255, pixels[i+c] + shift));
            }
        }
    }
}
'@

function Write-MonsterSprite($variant, $skin, $leg) {
    $file = "Blockzilla_0$variant.png"
    $bitmap = [Drawing.Bitmap]::FromFile("$PSScriptRoot/Sources/BlockZilla/$file")
    $area = [Drawing.Rectangle]::new(0, 0, $bitmap.Width, $bitmap.Height)
    $buffer = $bitmap.LockBits($area, 'ReadWrite', 'Format32bppArgb')
    try {
        $pixels = [byte[]]::new($buffer.Stride * $buffer.Height)
        [Runtime.InteropServices.Marshal]::Copy($buffer.Scan0, $pixels, 0, $pixels.Length)
        [MonsterLight]::Shade($pixels, $bitmap.Width, $bitmap.Height, $skin, $leg)
        [Runtime.InteropServices.Marshal]::Copy($pixels, 0, $buffer.Scan0, $pixels.Length)
    } finally {
        $bitmap.UnlockBits($buffer)
    }
    $bitmap.Save("$PSScriptRoot/../Assets/Resources/Graphics/BlockZilla/$file", [Drawing.Imaging.ImageFormat]::Png)
    $bitmap.Dispose()
}

Write-MonsterSprite 1 0x4c674c 0x283b28
Write-MonsterSprite 2 0x383a42 0x2d3038
Write-MonsterSprite 3 0x383a42 0x2d3038
Write-MonsterSprite 4 0x433f38 0x36322d
