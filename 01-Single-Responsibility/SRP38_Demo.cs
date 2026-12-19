using UnityEngine;

public class UrunSRP1
{
    public string urunAdi = "Klavye";
    public int stok = 100;
    public int birimFiyat = 250;
    public int toplamSatis = 0;
    public int toplamGelir = 0;
}


public class UrunSatisSRP1
{
    public void SatisYap(UrunSRP1 urun, int miktar)
    {

        if (miktar <= 0 || urun.stok < miktar)
        {
            Debug.LogWarning("Geçersiz satış miktarı!");
        }
        else
        {
            int satisTutari;
            urun.stok -= miktar;
            urun.toplamSatis += miktar;
            satisTutari = miktar * urun.birimFiyat;
            urun.toplamGelir += satisTutari;
        }
    }
}

public class UrunRaporSRP1
{
    public void RaporOlustur(UrunSRP1 urun)
    {
        Debug.Log("Ürün Adı: " + urun.urunAdi);
        Debug.Log("Stok: " + urun.stok);
        Debug.Log("Birim Fiyat: " + urun.birimFiyat);
        Debug.Log("Toplam Satış:" + urun.toplamSatis);
        Debug.Log("Toplam Gelir:" + urun.toplamGelir);
    }
}



public class SRP38_Demo : MonoBehaviour
{
    [ContextMenu("SRPTesti")]
    void SRPTesti()
    {
        UrunSRP1 urun = new UrunSRP1();
        UrunSatisSRP1 satis = new UrunSatisSRP1();
        UrunRaporSRP1 rapor = new UrunRaporSRP1();

        Debug.Log("1. satış");
        satis.SatisYap(urun, 20);
        rapor.RaporOlustur(urun);

        Debug.Log("2. satış");
        satis.SatisYap(urun, 10);
        rapor.RaporOlustur(urun);

        Debug.Log("100 adet satış denemesi: ");
        satis.SatisYap(urun, 100);
        rapor.RaporOlustur(urun);

        Debug.Log("-5 adet satış denemesi: ");
        satis.SatisYap(urun, -5);
        rapor.RaporOlustur(urun);

        Debug.Log("0 adet satış denemesi: ");
        satis.SatisYap(urun, 0);
        rapor.RaporOlustur(urun);
    }
}
