using System.Runtime.InteropServices;

class TiketBioskop
{
    private string namaPenonton;
    private string idBooking;
    private string judulFilm;
    public TiketBioskop(string namaPenonton, string idBooking, string judulFilm)
    {
        this.namaPenonton = namaPenonton;
        this.idBooking = idBooking;
        this.judulFilm = judulFilm;
    }
    public string NamaPenonton;
    {
        get { return namaPenonton; }
        set { namaPenonton = value; }
    }

    public string IdBooking
    {
        get { return idBooking; }
        set { idBooking = value; }
    }

    public string JudulFilm
    {
        get { return judulFilm; }
        set { judulFilm = value; }

    }
}
