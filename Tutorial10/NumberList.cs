using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Tutorial10
{
    public class NumberList : IEnumerable<int>
    {
        private List<int> data = new List<int>();

        public void Add(int value)
        {
            data.Add(value);
        }

        public IEnumerator<int> GetEnumerator()
        {
            for(int i = 0; i < data.Count; i+= 2)
            {
                yield return data[i];
            }
            //return new NumberEnumerator() { Data = data };
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public IEnumerable<int> Multiply(int value)
        {
            foreach(int i in data)
            {
                yield return i * value;
            }
        }
    }
}
