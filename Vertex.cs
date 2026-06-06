using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Kruskal_sMSTAlgorithm
{

  
    public class Vertex<T> : IEquatable<Vertex<T>> where T : notnull
    {
         public T Value { get; }

        public Vertex(T value)
        {
            Value = value;
        }

   
        public bool Equals(Vertex<T>? other)
        {
            if (other is null)
            {
                return false;
            }

        return EqualityComparer<T>.Default.Equals(Value, other.Value);
        }

        public override bool Equals(object? obj)
        {
            return Equals(obj as Vertex<T>);
        }

        public override int GetHashCode()
        {
            return EqualityComparer<T>.Default.GetHashCode(Value);
        }

        public override string ToString()
        {
            return Value.ToString() ?? string.Empty;
        }
    }
}