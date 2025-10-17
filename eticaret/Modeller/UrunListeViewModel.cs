namespace eticaret.Modeller
{
    public class UrunListeViewModel
    {
        public int Id { get; set; }
        public string UrunAdi { get; set; }
        public string KategoriAdi { get; set; }
        public decimal? Alis { get; set; }
        public decimal Satis { get; set; }
        public decimal? IndirimliFiyat { get; set; }
        public int Stok { get; set; }
        public string? Aciklama { get; set; }
    }
}
