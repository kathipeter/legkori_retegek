using System;
using System.Collections.Generic;
using System.Text;

namespace legkori_retegek
{
    internal class Legkor
    {
        private List<Legreteg> legretegek;
        private int lepes;

        public Legkor()
        {
            legretegek = new List<Legreteg>();
            lepes = 0;
        }
        public void LegretegHozzaadasa(Legreteg legreteg)
        {
            legretegek.Add(legreteg);
        }

        public void SzimulacioLepes(Idojaras aktualisIdojaras)
        {
            lepes++;

            List<Legreteg> felszall = new List<Legreteg>();
            foreach (Legreteg lr in legretegek)
            {
                felszall.Add(lr.Accept(aktualisIdojaras.state));
            }

            FelszallasEsEgyesulesKezelese(felszall);

            for (int i = 0; i < legretegek.Count; i++)
            {
                if (legretegek[i].Vastagsag < 0.5)
                {
                    Legreteg vekonyReteg = legretegek[i];
                    legretegek.RemoveAt(i);

                    bool egyesult = false;
                    for (int j = i; j < legretegek.Count; j++)
                    {
                        if (legretegek[j].GetType() == vekonyReteg.GetType())
                        {
                            legretegek[j].Hozzaad(vekonyReteg.Vastagsag);
                            egyesult = true;
                            break;
                        }
                    }

                    if (!egyesult && vekonyReteg.Vastagsag >= 0.5)
                    {
                        legretegek.Add(vekonyReteg);
                    }

                    i--;
                }
            }

            Console.WriteLine(lepes + ". lepes:");
            foreach(Legreteg lr in legretegek)
            {
                Console.WriteLine($"{lr.GetType().Name}: {lr.Vastagsag:F2}");
            }
            Console.WriteLine("");
        }
        private void FelszallasEsEgyesulesKezelese(List<Legreteg> felszall)
        {
            for (int i = 0; i < felszall.Count; i++)
            {
                if (felszall[i] == null)
                {
                    continue;
                }
                for (int j = i+1; j < legretegek.Count; j++)
                {
                    if (felszall[i].GetType() == legretegek[j].GetType())
                    {
                        legretegek[j].Hozzaad(felszall[i].Vastagsag);
                        felszall[i] = null;
                        break;
                    }
                }
                if (felszall[i] != null)
                {
                    if (felszall[i].Vastagsag >= 0.5)
                    {
                        legretegek.Add(felszall[i]);
                        felszall[i] = null;
                    }
                    else
                    {
                        felszall[i] = null;
                    }
                }
            }
        }
        public bool HianyzikValamelyikAnyag()
        {
            bool vanOxigen = false;
            bool vanOzon = false;
            bool vanSzendioxid = false;
            foreach (Legreteg lr in legretegek)
            {
                if(lr is Oxigen)
                {
                    vanOxigen = true;
                }
                else if (lr is Ozon)
                {
                    vanOzon = true;
                }
                else if (lr is Szendioxid)
                {
                    vanSzendioxid = true;
                }
            }
            return (!vanOxigen || !vanOzon || !vanSzendioxid);
        }
    }
}
