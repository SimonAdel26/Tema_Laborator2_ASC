// Laborator 2

using System.Runtime.InteropServices;
using static System.Runtime.InteropServices.JavaScript.JSType;

Console.WriteLine($"Introduceti prima oara baza care este numarul , numarul si baza in care doriti sa convertiti .");

// citire

int  b1, b2;
string n;
string line;
line = Console.ReadLine();
string[] p = line.Split(' ');
b1=int.Parse(p[0]);
n=p[1];
b2 = int.Parse(p[2]);

int poz = n.IndexOf('.'); // pozitia caracterului '.' in sir 

//Metoda - converire din baza 2 sau 3 sau ... 9 in baza 10
 void convert_in_10_1(int b1,int poz,string n ,out string nr)
{
    // calcularea a partea intreaga a numarului
    int intreg = 0;
    for (int i = 0; i < poz; i++)
    {
        int cif = n[i] - '0';
        intreg = intreg * 10 + cif;
    }

    int putere = 1, suma = 0;
    string numar = " ";
    while (intreg != 0)
    {
        suma = suma + (intreg % 10) * putere;
        putere = putere * b1;
        intreg = intreg / 10;
    }
    numar = Convert.ToString(suma);

    //calcularea a partea zecimala a numarului

    putere = b1; string zecimal = " ";
    float suma1 = 0f;
    for (int i = poz + 1; i < n.Length; i++)
    {
        int cif = n[i] - '0';

        float k = (float)cif / putere;
        suma1 = suma1 + k;
        putere = putere * b1;
    }

    zecimal = Convert.ToString(suma1);

    int punct = zecimal.IndexOf(".");
    numar = numar + zecimal.Substring(punct);
    nr = numar;
   
}

// Metoda - convertire din baza 11 sau 12 sau ... 16 in baza 10

void convert_in_10_2(int b1, int poz, string n, out string nr)
{
    string[] v = new string[6] { "A", "B", "C", "D", "E", "F" };
    string numar = " ";

    // calcularea a partea intreaga a numarului

    int intreg = 0, putere = 1, suma = 0;
    for (int i = poz - 1; i >= 0; i--)
    {
        if (n[i] >= '0' && n[i] <= '9')
        {
            int cif = n[i] - '0';
            suma = suma + cif * putere;
            putere = putere * b1;

        }
        else
        {
            for (int j = 0; j < v.Length; j++)
                if (n[i].ToString() == v[j])
                {

                    suma = suma + (j + 10) * putere;
                    putere = putere * b1;
                    break;
                }
        }

    }
    numar = Convert.ToString(suma);

    // calcularea a partea zecimala a numarului 

    putere = b1; string zecimal = " ";
    float suma1 = 0f;
    for (int i = poz + 1; i < n.Length; i++)
    {
        if (n[i] >= '0' && n[i] <= '9')
        {
            int cif = n[i] - '0';
            float k = (float)cif * 1 / putere;
            suma1 = suma1 + k;
            putere = putere * b1;

        }
        else
        {
            for (int j = 0; j < v.Length; j++)
                if (n[i].ToString() == v[j])
                {

                    suma1 = suma1 + (float)(j + 10) / putere;
                    putere = putere * b1;
                    break;
                }
        }

    }

    zecimal = Convert.ToString(suma1);

    int punct = zecimal.IndexOf(".");
    numar = numar + zecimal.Substring(punct);
    nr = numar;

}

//Metoda - convertire din baza 10 in baza 2 sau 3 sau ... 9

void convert_din_10_1(int b2, int poz, string n, out string nr)
{ 
    //calcularea a partea intreaga a numarului 
    int intreg = 0; string numar = " ";
    for (int i = 0; i < poz; i++)
    {
        int cif = n[i] - '0';
        intreg = intreg * 10 + cif;
    }

    int putere = 1, rest = 0, numar1 = 0;
    while (intreg != 0)
    {
        rest = intreg % b2;
        numar1 = rest * putere + numar1;
        putere = putere * 10;
        intreg = intreg / b2;
    }

    numar = Convert.ToString(numar1);

    //calcularea a partea zecimala a numarului

    string u = n.Substring(poz + 1);
    int pro = Convert.ToInt32(u);
    int d = n.Length - poz - 1;
    int zec = 0;
    string zecimal = " ";
    int f = 10;
    while (d > 1)
    {
        f = f * 10;
        d--;
    }

    decimal z = (decimal)pro / f;
    decimal s = z;
    decimal d1 = z * b2;
    d = (int)d1;
    z = (decimal)d1 - d;

    while (z != (int)z)
    {
        zec = zec * 10 + d;
        d1 = z * b2;
        d = (int)d1;
        z = (decimal)d1 - d;

        if (z == s) break;
    }
    zec = zec * 10 + d;

    zecimal = Convert.ToString(zec);

    numar = numar + '.' + zecimal;

    nr = numar;
}

//Metoda - convertire din baza 10 in baza 11 sau 12 sau ... 16

void convert_din_10_2(int b2, int poz, string n)
{
    string[] v = new string[6] { "A", "B", "C", "D", "E", "F" };
    int x = 0;

    //calcularea a partea intreaga a numarului 
    int intreg = 0; string numar = " ";
    for (int i = 0; i < poz; i++)
    {
        int cif = n[i] - '0';
        intreg = intreg * 10 + cif;
    }

    int putere = 1, rest = 0;
    string[] numar1 = new string[10000000];

    while (intreg != 0)
    {
        rest = intreg % b2;

        if (rest > 9)
        {
            if (x == 0)
            {
                numar1[x] = v[rest % 10];
                x++;
            }
            else
            {

                for (long d = x; d > 0; d--)
                    numar1[d] = numar1[d - 1];
                x++;

                numar1[0] = v[rest % 10];
            }
        }
        else
        {
            if (x == 0)
            {
                numar1[x] = Convert.ToString(rest);
            }

            for (long d = x; d > 0; d--)
                numar1[d] = numar1[d - 1];
            x++;

            numar1[0] = Convert.ToString(rest);
        }
        intreg = intreg / b2;

    }

    numar1[x] = ".";
    x++;

    //calcularea a partea zecimala a numarului

    string u = n.Substring(poz + 1);
    int pro = Convert.ToInt32(u);
    int d3 = n.Length - poz - 1;
    int f = 10;
    while (d3 > 1)
    {
        f = f * 10;
        d3--;
    }

    decimal z = (decimal)pro / f;
    decimal s = z;
    decimal d1 = z * b2;
    d3 = (int)d1;
    z = (decimal)d1 - d3;
    int ok = 0;

    while (z != (int)z)
    {
        if (d3 > 9)
        {
            if (x == 0)
            {
                numar1[x] = v[d3 % 10];
                x++;
            }
            else
            {

                numar1[x] = v[d3 % 10];
                x++;
            }
        }
        else
        {
            if (x == 0)
            {
                numar1[x] = Convert.ToString(d3);
            }


            numar1[x] = Convert.ToString(d3);
            x++;
        }

        d1 = z * b2;
        d3 = (int)d1;
        if (z == s)
        {

            ok = 1;
            break;
        }
        else
        {
            s = z;
        }
        z = (decimal)d1 - d3;
    }

    if (ok == 0)
    {
        if (d3 > 9)
        {
            if (x == 0)
            {
                numar1[x] = v[d3 % 10];
                x++;
            }
            else
            {

                numar1[x] = v[d3 % 10];
                x++;
            }
        }
        else
        {
            if (x == 0)
            {
                numar1[x] = Convert.ToString(d3);
                x++;
            }

            numar1[x] = Convert.ToString(d3);
            x++;
        }
    }
    else
    {
        numar1[x] = "(";
        x++;
        numar1[x]= Convert.ToString(d3);
        x++;
        numar1[x]= ")";
        x++;
    }

        Console.WriteLine(string.Join("", numar1));

}

// convertirea din baza 2 in baza 4 sau 8 sau 16

if(b1==2 && (b2 == 4 || b2 == 8 || b2 == 16))
{
    int numar=0;
    if (b2 == 4)
    {

        // calcularea a partea intreaga a numarului 

        int nr = Convert.ToInt32(n.Substring(0, poz));

        int putere = 1;
        while (nr != 0)
        {
            int part;
            if (nr < 10)
            {
                part = nr % 10;
                nr = nr / 10;
            }
            else
            {
                part = nr % 100;
                nr = nr / 100;
            }

            int altnr = 0, p2 = 1;
            while (part != 0)
            {
                int cif = part % 10;
                altnr = altnr + cif * p2;
                p2 = p2 * b1;
                part = part / 10;
            }
            numar = numar + putere * altnr;
            putere = putere * 10;

        }

        // calcularea a partea zecimala a numarului 
       string zecimal = " ";
      
        int ok = 0,r=0,numar2=0,p3=1,t=0;

        for (int i = poz + 1; i < n.Length; i=i+2)
        {
            if(i+1>=n.Length)
            {
                ok = 1;
                break;  
            }
            r = n[i] - '0';
            r = r * 10 + (n[i+1]-'0');

            int altnr = 0;
            p3 = 1;
            while (r != 0)
            {
                int cif = r % 10;
                altnr = altnr + cif * p3;
                p3 = p3* b1;
                r = r / 10;
            }
            if(t==0)
            {
                numar2 = altnr;
                t = 1;
            }
            else
            {
                numar2 = numar2*10+ altnr;
            }
               

        }

        if (ok == 1)
        {
            numar2 = numar2 *10 +(n[n.Length-1] - '0');
        }

        string o=Convert.ToString(numar)+"."+Convert.ToString(numar2);
        Console.WriteLine(o);

        return;
        
    }

    if (b2 == 8)
    {
        // calcularea a partea intreaga a numarului 

        int nr = Convert.ToInt32(n.Substring(0, poz));

        int putere = 1;
        while (nr != 0)
        {
            int part;
            if (nr < 10)
            {
                part = nr % 10;
                nr = nr / 10;
            }
            else
            {
                part = nr % 1000;
                nr = nr / 1000;
            }

            int altnr = 0, p2 = 1;
            while (part != 0)
            {
                int cif = part % 10;
                altnr = altnr + cif * p2;
                p2 = p2 * b1;
                part = part / 10;
            }
            numar = numar + putere * altnr;
            putere = putere * 10;

        }


        // calcularea a partea zecimala a numarului 
        string zecimal = " ";

        int ok = 0, r = 0, numar2 = 0, p3 = 1, t = 0, u1=0,u2=0;

        for (int i = poz + 1; i < n.Length; i = i + 3)
        {
            if (i + 1 >= n.Length || i+2>=n.Length)
            {
                if (i + 1 >= n.Length)
                    u1 = 1;
                else u2 = 1;

                    ok = 1;
                break;
            }
            r = n[i] - '0';
            r = r * 10 + (n[i + 1] - '0');
            r = r * 10 + (n[i + 2] - '0');

            int altnr = 0;
            p3 = 1;
            while (r != 0)
            {
                int cif = r % 10;
                altnr = altnr + cif * p3;
                p3 = p3 * b1;
                r = r / 10;
            }
            if (t == 0)
            {
                numar2 = altnr;
                t = 1;
            }
            else
            {
                numar2 = numar2 * 10 + altnr;
            }


        }

        if (ok == 1)
        {
            if(u1==1)
            {
                if(n[n.Length - 1] - '0'!=0)
                numar2 = numar2 * 10 + (n[n.Length - 1] - '0');
            }
            else
            {
                r = n[n.Length-2] - '0';
                r = r * 10 + (n[n.Length-1] - '0');
                r = r * 10 ;

                int altnr = 0;
                p3 = 1;
                while (r != 0)
                {
                    int cif = r % 10;
                    altnr = altnr + cif * p3;
                    p3 = p3 * b1;
                    r = r / 10;
                }
                if (t == 0)
                {
                    numar2 = altnr;
                    t = 1;
                }
                else
                {
                    numar2 = numar2 * 10 + altnr;
                }

            }
            
        }

        string o = Convert.ToString(numar) + "." + Convert.ToString(numar2);
        Console.WriteLine(o);

        return;
    }

    if (b2 == 16)
    {
        string[] v = new string[6] { "A", "B", "C", "D", "E", "F" };
        string[] x = new string[10000000];
        long nounr = 0;


        // calcularea a partea intreaga a numarului 

        int nr = Convert.ToInt32(n.Substring(0, poz));

        int putere = 1;
        while (nr != 0)
        {
            int part;
            if (nr < 10)
            {
                part = nr % 10;
                nr = nr / 10;
            }
            else
            {
                part = nr % 10000;
                nr = nr / 10000;
            }

            int altnr = 0, p2 = 1;
            while (part != 0)
            {
                int cif = part % 10;
                altnr = altnr + cif * p2;
                p2 = p2 * b1;
                part = part / 10;
            }

            if (altnr > 9)
            {
                if (nounr == 0)
                {
                    x[nounr] = v[altnr % 10];
                    nounr++;
                }
                else
                {

                    for (long d = nounr; d > 0; d--)
                        x[d] = x[d - 1];
                    nounr++;

                    x[0] = v[altnr % 10];
                }
            }
            else
            {

                if (nounr == 0)
                {
                    x[nounr] = Convert.ToString(altnr);
                }

                for (long d = nounr; d > 0; d--)
                    x[d] = x[d - 1];
                nounr++;

                x[0] = Convert.ToString(altnr);

            }


        }

        x[nounr] = ".";
        nounr++;

        // calcularea a partea zecimala a numarului 
        string zecimal = " ";

        int ok = 0, r = 0, numar2 = 0, p3 = 1, t = 0, u1 = 0, u2 = 0,u3=0;

        for (int i = poz + 1; i < n.Length; i = i + 4)
        {
            if (i + 1 >= n.Length || i + 2 >= n.Length || i+3>=n.Length)
            {
                if (i + 1 >= n.Length)
                    u1 = 1;
                else if(i+ 2 >= n.Length)
                    u2 = 1;
                else
                    u3 = 1;

                ok = 1;
                break;
            }
            r = n[i] - '0';
            r = r * 10 + (n[i + 1] - '0');
            r = r * 10 + (n[i + 2] - '0');
            r = r * 10 + (n[i + 3] - '0');

            int altnr = 0;
            p3 = 1;
            while (r != 0)
            {
                int cif = r % 10;
                altnr = altnr + cif * p3;
                p3 = p3 * b1;
                r = r / 10;
            }

            if (altnr > 9)
            {
                if (nounr == 0)
                {
                    x[nounr] = v[altnr % 10];
                    nounr++;
                }
                else
                {

                    x[nounr] = v[altnr % 10];
                    nounr++;
                }
            }
            else
            {

                if (nounr == 0)
                {
                    x[nounr] = Convert.ToString(altnr);
                }

                x[nounr] = Convert.ToString(altnr);
                nounr++;

            }

        }

        if (ok == 1)
        {
            if (u1 == 1)
            {
                if (n[n.Length - 3] - '0' != 0)
                {
                    r = n[n.Length - 3] - '0';
                    r = r * 1000;

                    int altnr = 0;
                    p3 = 1;
                    while (r != 0)
                    {
                        int cif = r % 10;
                        altnr = altnr + cif * p3;
                        p3 = p3 * b1;
                        r = r / 10;
                    }

                    if (altnr > 9)
                    {
                        if (nounr == 0)
                        {
                            x[nounr] = v[altnr % 10];
                            nounr++;
                        }
                        else
                        {

                            x[nounr] = v[altnr % 10];
                            nounr++;
                        }
                    }
                    else
                    {

                        if (nounr == 0)
                        {
                            x[nounr] = Convert.ToString(altnr);
                        }

                        x[nounr] = Convert.ToString(altnr);
                        nounr++;

                    }
                }
                   
            }
            else if(u2==1)
            {
                r = n[n.Length - 3] - '0';
                r = r * 10 + (n[n.Length - 2] - '0');
                r = r * 100;

                int altnr = 0;
                p3 = 1;
                while (r != 0)
                {
                    int cif = r % 10;
                    altnr = altnr + cif * p3;
                    p3 = p3 * b1;
                    r = r / 10;
                }

                if (altnr > 9)
                {
                    if (nounr == 0)
                    {
                        x[nounr] = v[altnr % 10];
                        nounr++;
                    }
                    else
                    {

                        x[nounr] = v[altnr % 10];
                        nounr++;
                    }
                }
                else
                {

                    if (nounr == 0)
                    {
                        x[nounr] = Convert.ToString(altnr);
                    }

                    x[nounr] = Convert.ToString(altnr);
                    nounr++;

                }
            }
            else
            {
                r = n[n.Length - 3] - '0';
                r = r * 10 + (n[n.Length - 2] - '0');
                r = r * 10 + (n[n.Length - 1] - '0');
                r = r * 10;

                int altnr = 0;
                p3 = 1;
                while (r != 0)
                {
                    int cif = r % 10;
                    altnr = altnr + cif * p3;
                    p3 = p3 * b1;
                    r = r / 10;
                }

                if (altnr > 9)
                {
                    if (nounr == 0)
                    {
                        x[nounr] = v[altnr % 10];
                        nounr++;
                    }
                    else
                    {

                        x[nounr] = v[altnr % 10];
                        nounr++;
                    }
                }
                else
                {

                    if (nounr == 0)
                    {
                        x[nounr] = Convert.ToString(altnr);
                    }

                    x[nounr] = Convert.ToString(altnr);
                    nounr++;

                }
            }

        }

        Console.WriteLine(string.Join("", x));

        return;
    }

}

// convertirea din baza 4 in baza 16

if(b1==4 && b2==16)
{
    string[] v = new string[6] { "A", "B", "C", "D", "E", "F" };
    string[] x = new string[10000000];
    long nounr = 0;

    // calcularea a partea intreaga a numarului 

    int nr = Convert.ToInt32(n.Substring(0, poz));

    int putere = 1;
    while (nr != 0)
    {
        int part;
        if (nr < 10)
        {
            part = nr % 10;
            nr = nr / 10;
        }
        else
        {
            part = nr % 100;
            nr = nr / 100;
        }

        int altnr = 0, p2 = 1;
        while (part != 0)
        {
            int cif = part % 10;
            altnr = altnr + cif * p2;
            p2 = p2 * b1;
            part = part / 10;
        }

        if (altnr > 9)
        {
            if (nounr == 0)
            {
                x[nounr] = v[altnr % 10];
                nounr++;
            }
            else
            {

                for (long d = nounr; d > 0; d--)
                    x[d] = x[d - 1];
                nounr++;

                x[0] = v[altnr % 10];
            }
        }
        else
        {

            if (nounr == 0)
            {
                x[nounr] = Convert.ToString(altnr);
            }

            for (long d = nounr; d > 0; d--)
                x[d] = x[d - 1];
            nounr++;

            x[0] = Convert.ToString(altnr);

        }


    }

    x[nounr] = ".";
    nounr++;

    // calcularea a partea zecimala a numarului 
    string zecimal = " ";

    int ok = 0, r = 0, numar2 = 0, p3 = 1, t = 0;

    for (int i = poz + 1; i < n.Length; i = i + 2)
    {
        if (i + 1 >= n.Length)
        {
            ok = 1;
            break;
        }
        r = n[i] - '0';
        r = r * 10 + (n[i + 1] - '0');

        int altnr = 0;
        p3 = 1;
        while (r != 0)
        {
            int cif = r % 10;
            altnr = altnr + cif * p3;
            p3 = p3 * b1;
            r = r / 10;
        }

        if (altnr > 9)
        {
            if (nounr == 0)
            {
                x[nounr] = v[altnr % 10];
                nounr++;
            }
            else
            {

                x[nounr] = v[altnr % 10];
                nounr++;
            }
        }
        else
        {

            if (nounr == 0)
            {
                x[nounr] = Convert.ToString(altnr);
            }

            x[nounr] = Convert.ToString(altnr);
            nounr++;

        }

    }

    if (ok == 1)
    {
        r = n[n.Length - 1] - '0';
        r = r * 1000;

        int altnr = 0;
        p3 = 1;
        while (r != 0)
        {
            int cif = r % 10;
            altnr = altnr + cif * p3;
            p3 = p3 * b1;
            r = r / 10;
        }

        if (altnr > 9)
        {
            if (nounr == 0)
            {
                x[nounr] = v[altnr % 10];
                nounr++;
            }
            else
            {

                x[nounr] = v[altnr % 10];
                nounr++;
            }
        }
        else
        {

            if (nounr == 0)
            {
                x[nounr] = Convert.ToString(altnr);
            }

            x[nounr] = Convert.ToString(altnr);
            nounr++;

        }

    }

    Console.WriteLine(string.Join("", x));

    return;
}

// convertirea din baza 2,3,...,9 in baza 10

if (b1<10 && b2 == 10)
{
    string numar=" ";
    convert_in_10_1(b1,poz,n,out numar);
    Console.WriteLine(numar);

}

// convertirea din baza 11,12,...,16 in baza 10

if(b1>10 && b2 == 10)
{
    string numar = " ";
    convert_in_10_2(b1, poz, n, out numar);
    Console.WriteLine(numar);
    return;
}

// convertirea din baza 10 in baza 2 sau 3 sau ... 9 

if(b1==10 && b2<10)
{
    string numar = " ";
    convert_din_10_1(b2, poz, n, out numar);
    Console.WriteLine(numar);

    return;

}

// convertirea din baza 10 in baza 11 sau 12 sau ... 16

if(b1==10 && b2>10)
{
    convert_din_10_2(b2, poz, n);
    return;

}

// convertirea din baza 11 sau 12 sau ... 16 in baza 2 sau 3 sau ... 9 

if(b1>10 && b2<10)
{
    
    string numar = " ";
    convert_in_10_2(b1, poz, n, out numar);
    int pozitie = numar.IndexOf(".");
    convert_din_10_1(b2, pozitie, numar, out numar);
    Console.WriteLine(numar);
    return;
}

// convertirea din baza 11 sau 12 sau ... 16 in baza 11 sau 12 sau ... 16 

if(b1>10 && b2>10)
{
    string numar = " ";
    convert_in_10_2(b1, poz, n, out numar);
    int pozitie = numar.IndexOf(".");
    convert_din_10_2(b2, pozitie, numar);
    return;
}

// convertirea din baza 2 sau 3 sau ... 9 in baza 2 sau 3 sau ... 9

if (b1 < 10 && b2 < 10)
{
    string numar = " ";
    convert_in_10_1(b1, poz, n, out numar);
    int pozitie = numar.IndexOf(".");
    convert_din_10_1(b2, pozitie, numar, out numar);
    Console.WriteLine(numar);
    return;
}

// convertirea din baza 2 sau 3 sau ... 9 in baza 11 sau 12 sau ... 16

if(b1<10 && b2>10)
{
    string numar = " ";
    convert_in_10_1(b1, poz, n, out numar);
    int pozitie = numar.IndexOf(".");
    convert_din_10_2(b2, pozitie, numar);
    return;
}

