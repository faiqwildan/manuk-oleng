using UnityEngine;

public class SkinInfo
{
    public int Id;
    public string Name;
    public int Price;
    public string Description;
    public string Prefix;      // awalan nama sprite: Prefix + nomor frame (0..2)
}

/// <summary>Daftar skin burung. Skin 0 gratis dan selalu terbuka.</summary>
public static class SkinCatalog
{
    public static readonly SkinInfo[] All = new SkinInfo[]
    {
        Make(0, "Blangkon", 0, "Burung klasik berblangkon khas Jawa.", "bird_"),
        Make(1, "Batik Biru", 50, "Berbalut batik kawung dan udeng biru.", "skin1_"),
        Make(2, "Petani Caping", 75, "Pak Tani dengan caping anyaman bambu.", "skin2_"),
        Make(3, "Penari Jawa", 120, "Jamang, melati, dan sampur kuning.", "skin3_"),
        Make(4, "Prabu Emas", 200, "Raja berkuluk emas dan kalung permata.", "skin4_"),
        Make(5, "Merak Hijau", 150, "Merak anggun berekor mata biru.", "skin5_")
    };

    static SkinInfo Make(int id, string name, int price, string desc, string prefix)
    {
        SkinInfo s = new SkinInfo();
        s.Id = id;
        s.Name = name;
        s.Price = price;
        s.Description = desc;
        s.Prefix = prefix;
        return s;
    }

    public static SkinInfo Get(int id)
    {
        if (id < 0 || id >= All.Length) id = 0;
        return All[id];
    }

    public static Sprite Frame(int id, int frame)
    {
        return AssetLoader.GetSprite(Get(id).Prefix + frame);
    }
}
