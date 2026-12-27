namespace SalonTakip.UI;

// Tüm formların ortak kullandığı küçük yardımcılar.
public static class FormYardimcisi
{
    // ArgumentException mesajın sonuna " (Parameter 'ad')" ekler.
    // Bu teknik ek kullanıcıya gösterilmez, yalnızca iş kuralı mesajı kalır.
    public static string HataMesaji(Exception ex)
    {
        string mesaj = ex.Message;

        if (ex is ArgumentException ae && !string.IsNullOrEmpty(ae.ParamName))
        {
            int parametreYeri = mesaj.IndexOf("'" + ae.ParamName + "'", StringComparison.Ordinal);
            if (parametreYeri > 0)
            {
                int kesim = mesaj.LastIndexOf(" (", parametreYeri, StringComparison.Ordinal);
                if (kesim > 0)
                    return mesaj[..kesim];
            }
        }

        return mesaj;
    }
}