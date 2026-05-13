using System;
using System.Collections.Generic;
using System.Text;

namespace aplicatie_concurs
{
    public class Nod
    {
        public int id;
        public int eticheta;
        public float x, y;
    }

    public class Muchie
    {
        public Nod sursa;
        public Nod destinatie;
        public bool orientat = false;
    }

    public class Graf
    {
        public List<Nod> noduri=new List<Nod>();
        public List<Muchie> muchii=new List<Muchie>();
        public bool orientat;

        public Graf(bool tip)
        {
            this.orientat = tip;
        }
    }
}
