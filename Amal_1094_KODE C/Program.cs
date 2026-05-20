// UTS KODE SOAL C 

abstract class TiketBioskop
{
    private String namaPenonton;
    private String idBooking;
    private String judulFilm;


    public TiketBioskop(String namaPenonton, String idBooking, String judulFilm)
    {
        this.namaPenonton = namaPenonton;
        this.idBooking = idBooking;
        this.judulFilm = judulFilm;
    }

    public String getNamaPenonton()
    {
        return namaPenonton;
    }

    public void setNamaPenonton(String namaPenonton)
    {
        this.namaPenonton = namaPenonton;
    }

    public String getIdBooking()
    {
        return idBooking;
    }

    public void setIdBooking(String idBooking)
    {
        this.idBooking = idBooking;
    }

    public String getJudulFilm()
    {
        return judulFilm;
    }

    public void setJudulFilm(String judulFilm)
    {
        this.judulFilm = judulFilm;
    }


    public void tampilInfo()

    {
        Console.WriteLine();
    }

}
   


    


