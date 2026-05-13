using System;
using System.Collections.Generic;
using System.Text;

namespace aplicatie_concurs
{
    public class GrafLogic
    {
        private bool orientat;
        private Dictionary<int, List<int>> listaAdiacenta = new Dictionary<int, List<int>>();

        public GrafLogic(bool tip)
        {
            this.orientat = tip;
        }

        public void AdaugaNod(int id)
        {
            if (!listaAdiacenta.ContainsKey(id))
                listaAdiacenta[id] = new List<int>();
        }

        public bool ExistaMuchie(int sursa, int dest)
        {
            if (!listaAdiacenta.ContainsKey(sursa))
                return false;
            return listaAdiacenta[sursa].Contains(dest);
        }

        public void AdaugaMuchie(int sursa, int dest)
        {
            if (ExistaMuchie(sursa, dest))
                return;
            listaAdiacenta[sursa].Add(dest);
            if (!orientat)
                listaAdiacenta[dest].Add(sursa);
        }

        public void StergeNod(int id)
        {
            listaAdiacenta.Remove(id);
            foreach (var lista in listaAdiacenta.Values)
                lista.Remove(id);
        }

        public void StergeMuchie(int sursa, int dest)
        {
            listaAdiacenta[sursa].Remove(dest);
            if (!orientat)
                listaAdiacenta[dest].Remove(sursa);
        }

        public List<int> GetVecini(int id)
        {
            if (!listaAdiacenta.ContainsKey(id))
                return new List<int>();
            return listaAdiacenta[id];
        }
    }
}
