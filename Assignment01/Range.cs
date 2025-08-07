using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Assignment01
{
    internal class Range<T> where T : INumber, IComparable<T>
    {
        public T Minimum { get; set; }
        public T Maximum { get; set; }

        public Range(T min,  T max)
        {
            Minimum = min;
            Maximum = max;
        }

        public Range()
        {
        }

        public bool IsInRange(T value)
        {
            return CompareTo(Maximum) < 0 && CompareTo(Minimum) > 0 ; 
        }

     

        public int CompareTo(T? other)
        {
            throw new NotImplementedException();
        }


        public static bool operator <(Range<T> left, Range<T> right)
        {
            return left.CompareTo(right) < 0;
        }

        public static bool operator <=(Range<T> left, Range<T> right)
        {
            return left.CompareTo(right) <= 0;
        }

        public static bool operator >(Range<T> left, Range<T> right)
        {
            return left.CompareTo(right) > 0;
        }

        public static bool operator >=(Range<T> left, Range<T> right)
        {
            return left.CompareTo(right) >= 0;
        }

        public static bool operator <(Range<T> left, T right)
        {
            return left.CompareTo(right) < 0;
        }

        public static bool operator <=(Range<T> left, T right)
        {
            return left.CompareTo(right) <= 0;
        }

        public static bool operator >(Range<T> left, T right)
        {
            return left.CompareTo(right) > 0;
        }

        public static bool operator >=(Range<T> left, T right)
        {
            return left.CompareTo(right) >= 0;
        }
    }
}
