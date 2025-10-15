string metn = "Bu bir custom  contains methodudur.";
string search = "";   
bool isexit= false;
if (search == null)
{
    //case sensitive olmamasi ucun butun herfleri tolower metodu ile kicildirik
    metn = metn.ToLower();
    search = search.ToLower();
    for (int i = 0; i <= metn.Length - search.Length; i++)    //çıxırıq çünki indeksi aşmayaq deyə
    {
        //string new = ""; -new istifade etmek olmurmus(??)
        string strnew = "";
        for (int j = 0; j < search.Length; j++)
        {
            //strnew += search[i + j];
            strnew += metn[i + j];
        }
        if (strnew == search)
        {
            isexit = true;
            break;
        }
    }
}
    Console.WriteLine(isexit);


   