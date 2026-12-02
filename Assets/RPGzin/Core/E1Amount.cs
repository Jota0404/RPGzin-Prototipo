using System;

namespace RPGzin.Core
{
    // Nonnegative, exact quantities in HP units. The default value represents zero.
    public readonly struct E1Amount : IComparable<E1Amount>, IEquatable<E1Amount>
    {
        public long Numerator { get; }
        readonly long denominator;
        public long Denominator => denominator == 0 ? 1 : denominator;

        public E1Amount(long numerator, long denominator = 1)
        {
            if (numerator < 0 || denominator <= 0) throw new ArgumentOutOfRangeException(nameof(numerator));
            long gcd = Gcd(numerator, denominator);
            Numerator = numerator / gcd;
            this.denominator = denominator / gcd;
        }

        static long Gcd(long left, long right)
        {
            while (right != 0)
            {
                long remainder = left % right;
                left = right;
                right = remainder;
            }
            return left;
        }

        public int CompareTo(E1Amount other)
        {
            // Compare continued fractions to avoid overflowing cross-products.
            long left = Numerator, leftDivisor = Denominator;
            long right = other.Numerator, rightDivisor = other.Denominator;
            int direction = 1;
            while (true)
            {
                int comparison = (left / leftDivisor).CompareTo(right / rightDivisor);
                if (comparison != 0) return direction * comparison;
                long leftRemainder = left % leftDivisor;
                long rightRemainder = right % rightDivisor;
                if (leftRemainder == 0 || rightRemainder == 0)
                    return direction * leftRemainder.CompareTo(rightRemainder);
                left = leftDivisor;
                leftDivisor = leftRemainder;
                right = rightDivisor;
                rightDivisor = rightRemainder;
                direction = -direction;
            }
        }

        public bool Equals(E1Amount other) => Numerator == other.Numerator && Denominator == other.Denominator;
        public override bool Equals(object obj) => obj is E1Amount other && Equals(other);
        public override int GetHashCode() => unchecked(Numerator.GetHashCode() * 397 ^ Denominator.GetHashCode());
        public override string ToString() => Denominator == 1 ? Numerator.ToString() : $"{Numerator}/{Denominator}";

        internal int FloorInt() => checked((int)(Numerator / Denominator));

        internal E1Amount Add(E1Amount other) => Combine(other, subtract: false);

        // The caller supplies the smaller quantity when subtracting.
        internal E1Amount Subtract(E1Amount other) => Combine(other, subtract: true);

        E1Amount Combine(E1Amount other, bool subtract)
        {
            long gcd = Gcd(Denominator, other.Denominator);
            long left = Denominator / gcd;
            long right = other.Denominator / gcd;
            checked
            {
                long rhs = other.Numerator * left;
                long numerator = Numerator * right + (subtract ? -rhs : rhs);
                long cancel = Gcd(numerator, gcd);
                return new E1Amount(numerator / cancel, left * (other.Denominator / cancel));
            }
        }

        internal E1Amount Multiply(E1Amount other)
        {
            long left = Gcd(Numerator, other.Denominator);
            long right = Gcd(other.Numerator, Denominator);
            checked
            {
                return new E1Amount((Numerator / left) * (other.Numerator / right),
                    (Denominator / right) * (other.Denominator / left));
            }
        }

        internal E1Amount Divide(E1Amount divisor) => Multiply(new E1Amount(divisor.Denominator, divisor.Numerator));
    }
}
