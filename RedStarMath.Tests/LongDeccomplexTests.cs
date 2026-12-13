namespace RedStarMath.Tests;

[TestClass]
public class LongDeccomplexTests
{
	private static readonly int MantissaLength = 300;

	[TestMethod]
	public void ComplexTest()
	{
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		var counter = 0;
		List<byte> bytes = new(1024);
	l1:
		var lc = ConstructLongComplex(bytes, random);
		LongDeccomplex lmc = new(lc, MantissaLength);
		Validate();
		var actions = new[]
		{
			() =>
			{
				var op = (byte)random.Next(256);
				lc += op;
				lmc += op;
				Validate();
			}, () =>
			{
				var op = (byte)random.Next(256);
				lc -= op;
				lmc -= op;
				Validate();
			}, () =>
			{
				var op = (byte)random.Next(256);
				lc *= op;
				lmc *= op;
				Validate();
			}, () =>
			{
				var op = (byte)random.Next(256);
				if (op == 0)
					return;
				lc /= op;
				lmc /= op;
				Validate();
			}, () =>
			{
				var op = random.Next();
				lc += op;
				lmc += op;
				Validate();
			}, () =>
			{
				var op = random.Next();
				lc -= op;
				lmc -= op;
				Validate();
			}, () =>
			{
				var op = random.Next();
				lc *= op;
				lmc *= op;
				Validate();
			}, () =>
			{
				var op = random.Next();
				if (op == 0)
					return;
				lc /= op;
				lmc /= op;
				Validate();
			}, () =>
			{
				var op = (uint)random.Next() + (random.Next(2) == 0 ? 0 : 1u << 31);
				lc += op;
				lmc += op;
				Validate();
			}, () =>
			{
				var op = (uint)random.Next() + (random.Next(2) == 0 ? 0 : 1u << 31);
				lc -= op;
				lmc -= op;
				Validate();
			}, () =>
			{
				var op = (uint)random.Next() + (random.Next(2) == 0 ? 0 : 1u << 31);
				lc *= op;
				lmc *= op;
				Validate();
			}, () =>
			{
				var op = (uint)random.Next() + (random.Next(2) == 0 ? 0 : 1u << 31);
				if (op == 0)
					return;
				lc /= op;
				lmc /= op;
				Validate();
			}, () =>
			{
				var op = random.NextInt64();
				lc += op;
				lmc += op;
				Validate();
			}, () =>
			{
				var op = random.NextInt64();
				lc -= op;
				lmc -= op;
				Validate();
			}, () =>
			{
				var op = random.NextInt64();
				lc *= op;
				lmc *= op;
				Validate();
			}, () =>
			{
				var op = random.NextInt64();
				if (op == 0)
					return;
				lc /= op;
				lmc /= op;
				Validate();
			}, () =>
			{
				var op = (ulong)random.NextInt64() + (random.Next(2) == 0 ? 0 : 1uL << 63);
				lc += op;
				lmc += op;
				Validate();
			}, () =>
			{
				var op = (ulong)random.NextInt64() + (random.Next(2) == 0 ? 0 : 1uL << 63);
				lc -= op;
				lmc -= op;
				Validate();
			}, () =>
			{
				var op = (ulong)random.NextInt64() + (random.Next(2) == 0 ? 0 : 1uL << 63);
				lc *= op;
				lmc *= op;
				Validate();
			}, () =>
			{
				var op = (ulong)random.NextInt64() + (random.Next(2) == 0 ? 0 : 1uL << 63);
				if (op == 0)
					return;
				lc /= op;
				lmc /= op;
				Validate();
			}, () =>
			{
				var op = BitConverter.UInt64BitsToDouble((ulong)random.NextInt64() + (random.Next(2) == 0 ? 0 : 1uL << 63));
				lc += op;
				lmc += op;
				Validate();
			}, () =>
			{
				var op = BitConverter.UInt64BitsToDouble((ulong)random.NextInt64() + (random.Next(2) == 0 ? 0 : 1uL << 63));
				lc -= op;
				lmc -= op;
				Validate();
			}, () =>
			{
				var op = BitConverter.UInt64BitsToDouble((ulong)random.NextInt64() + (random.Next(2) == 0 ? 0 : 1uL << 63));
				lc *= op;
				lmc *= op;
				Validate();
			}, () =>
			{
				var op = BitConverter.UInt64BitsToDouble((ulong)random.NextInt64() + (random.Next(2) == 0 ? 0 : 1uL << 63));
				if (op.Equals(0))
					return;
				lc /= op;
				lmc /= op;
				Validate();
			}, () =>
			{
				Complex op
					= new(BitConverter.UInt64BitsToDouble((ulong)random.NextInt64() + (random.Next(2) == 0 ? 0 : 1uL << 63)),
					BitConverter.UInt64BitsToDouble((ulong)random.NextInt64() + (random.Next(2) == 0 ? 0 : 1uL << 63)));
				lc += op;
				lmc += op;
				Validate();
			}, () =>
			{
				Complex op
					= new(BitConverter.UInt64BitsToDouble((ulong)random.NextInt64() + (random.Next(2) == 0 ? 0 : 1uL << 63)),
					BitConverter.UInt64BitsToDouble((ulong)random.NextInt64() + (random.Next(2) == 0 ? 0 : 1uL << 63)));
				lc -= op;
				lmc -= op;
				Validate();
			}, () =>
			{
				Complex op
					= new(BitConverter.UInt64BitsToDouble((ulong)random.NextInt64() + (random.Next(2) == 0 ? 0 : 1uL << 63)),
					BitConverter.UInt64BitsToDouble((ulong)random.NextInt64() + (random.Next(2) == 0 ? 0 : 1uL << 63)));
				lc *= op;
				lmc *= op;
				Validate();
			}, () =>
			{
				Complex op
					= new(BitConverter.UInt64BitsToDouble((ulong)random.NextInt64() + (random.Next(2) == 0 ? 0 : 1uL << 63)),
					BitConverter.UInt64BitsToDouble((ulong)random.NextInt64() + (random.Next(2) == 0 ? 0 : 1uL << 63)));
				if (op.Equals(0))
					return;
				lc /= op;
				lmc /= op;
				Validate();
			}, () =>
			{
				if (random.Next(100) != 0)
					return;
				var op = ConstructLongComplex(bytes, random);
				lc += op;
				lmc += op;
				Validate();
			}, () =>
			{
				if (random.Next(100) != 0)
					return;
				var op = ConstructLongComplex(bytes, random);
				lc -= op;
				lmc -= op;
				Validate();
			}, () =>
			{
				if (random.Next(100) != 0)
					return;
				var op = ConstructLongComplex(bytes, random);
				lc *= op;
				lmc *= op;
				Validate();
			}, () =>
			{
				if (random.Next(100) != 0)
					return;
				var op = ConstructLongComplex(bytes, random);
				if (op == 0)
					return;
				lc /= op;
				lmc /= op;
				Validate();
			},
		};
		for (var i = 0; i < 500; i++)
		{
			lmc = new(lc, MantissaLength);
			actions.Random(random)();
		}
		if (counter++ < 50)
			goto l1;
		void Validate()
		{
			if (lc.Real.IsInfinity() || lc.Real.IsNaN() || lc.Imaginary.IsInfinity() || lc.Imaginary.IsNaN())
			{
				lc = ConstructLongComplex(bytes, random);
				lmc = new(lc);
			}
			if (lc.Real.IsNaN() && lmc.Real.IsNaN() || lc.Imaginary.IsNaN() && lmc.Imaginary.IsNaN())
				return;
			Assert.IsLessThanOrEqualTo(LongReal.Max(lc.Abs(), 1).Shift(-MantissaLength * 5 / 8), (lc - (LongComplex)lmc).Abs());
		}
	}

	private static LongComplex ConstructLongComplex(List<byte> bytes, Random random)
	{
		bytes.FillInPlace(random.Next(251), _ => (byte)random.Next(256));
		var @base = new MpuT(bytes.AsSpan(), RandomOrder());
		bytes.FillInPlace(random.Next(5), _ => (byte)random.Next(256));
		if (random.Next(2) == 0)
			bytes.Resize(4);
		else
			bytes.ResizeLeft(4);
		var shift = BitConverter.ToInt32(bytes.AsSpan());
		var lr = new LongReal(@base, MantissaLength).Shift(shift);
		bytes.FillInPlace(random.Next(251), _ => (byte)random.Next(256));
		@base = new MpuT(bytes.AsSpan(), RandomOrder());
		bytes.FillInPlace(random.Next(5), _ => (byte)random.Next(256));
		if (random.Next(2) == 0)
			bytes.Resize(4);
		else
			bytes.ResizeLeft(4);
		shift = BitConverter.ToInt32(bytes.AsSpan());
		var lr2 = new LongReal(@base, MantissaLength).Shift(shift);
		return new(lr, lr2);
		int RandomOrder() => random.Next(2) * 2 - 1;
	}

	[TestMethod]
	public void TestEquals()
	{
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		List<byte> bytes = new(1024);
		for (var i = 0; i < 5000; i++)
		{
			bytes.FillInPlace(random.Next(9), _ => (byte)random.Next(256));
			if (random.Next(2) == 0)
				bytes.Resize(8);
			else
				bytes.ResizeLeft(8);
			var r = BitConverter.ToDouble(bytes.AsSpan());
			bytes.FillInPlace(random.Next(9), _ => (byte)random.Next(256));
			if (random.Next(2) == 0)
				bytes.Resize(8);
			else
				bytes.ResizeLeft(8);
			var r2 = BitConverter.ToDouble(bytes.AsSpan());
			Complex c = new(r, r2);
			LongDeccomplex lmc = new(r, r2);
			ProcessA(lmc, c);
		}
		void ProcessA(LongDeccomplex lmc, Complex c)
		{
			dynamic num = lmc;
			ProcessB(lmc, c, num);
			num = lmc + 1;
			ProcessB(lmc, c, num);
			num = lmc - 1;
			ProcessB(lmc, c, num);
			num = lmc * 2;
			ProcessB(lmc, c, num);
			num = lmc / 2;
			ProcessB(lmc, c, num);
			num = lmc * 3;
			ProcessB(lmc, c, num);
			num = lmc / 3;
			ProcessB(lmc, c, num);
			num = (byte)0;
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num), lmc.Equals(num));
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num), lmc.Equals((object)num));
			num = (short)0;
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num), lmc.Equals(num));
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num), lmc.Equals((object)num));
			num = (ushort)0;
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num), lmc.Equals(num));
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num), lmc.Equals((object)num));
			num = 0;
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num), lmc.Equals(num));
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num), lmc.Equals((object)num));
			num = 0u;
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num), lmc.Equals(num));
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num), lmc.Equals((object)num));
			num = 0L;
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num), lmc.Equals(num));
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num), lmc.Equals((object)num));
			num = 0uL;
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num), lmc.Equals(num));
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num), lmc.Equals((object)num));
			num = MpuT.Zero;
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num), lmc.Equals(num));
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num), lmc.Equals((object)num));
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num), num.Equals(lmc));
			num = MpzT.Zero;
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num), lmc.Equals(num));
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num), lmc.Equals((object)num));
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num), num.Equals(lmc));
			num = 0f;
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num), lmc.Equals(num));
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num), lmc.Equals((object)num));
			num = 0d;
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num), lmc.Equals(num));
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num), lmc.Equals((object)num));
			num = LongComplex.Zero;
			Assert.AreEqual(lmc.Equals(c) && num.Equals(c), lmc.Equals(num));
			Assert.AreEqual(lmc.Equals(c) && num.Equals(c), lmc.Equals((object)num));
			Assert.AreEqual(lmc.Equals(c) && num.Equals(c), num.Equals(lmc));
			num = LongDeccomplex.Zero;
			Assert.AreEqual(lmc.Equals(c) && num.Equals(c), lmc.Equals(num));
			Assert.AreEqual(lmc.Equals(c) && num.Equals(c), lmc.Equals((object)num));
			Assert.AreEqual(lmc.Equals(c) && num.Equals(c), num.Equals(lmc));
		}
		void ProcessB(LongDeccomplex lmc, Complex c, dynamic num)
		{
			dynamic num2 = (byte)num.Real;
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num2), lmc.Equals(num2));
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num2), lmc.Equals((object)num2));
			num2 = (short)num.Real;
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num2), lmc.Equals(num2));
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num2), lmc.Equals((object)num2));
			num2 = (ushort)num.Real;
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num2), lmc.Equals(num2));
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num2), lmc.Equals((object)num2));
			num2 = (int)num.Real;
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num2), lmc.Equals(num2));
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num2), lmc.Equals((object)num2));
			num2 = (uint)num.Real;
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num2), lmc.Equals(num2));
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num2), lmc.Equals((object)num2));
			num2 = (long)num.Real;
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num2), lmc.Equals(num2));
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num2), lmc.Equals((object)num2));
			num2 = (ulong)num.Real;
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num2), lmc.Equals(num2));
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num2), lmc.Equals((object)num2));
			num2 = (MpzT)num.Real;
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num2), lmc.Equals(num2));
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num2), lmc.Equals((object)num2));
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num2), num2.Equals(lmc));
			num2 = (float)num.Real;
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num2), lmc.Equals(num2));
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num2), lmc.Equals((object)num2));
			num2 = (double)num.Real;
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num2), lmc.Equals(num2));
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num2), lmc.Equals((object)num2));
			num2 = (Complex)num;
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num2), lmc.Equals(num2));
			Assert.AreEqual(lmc.Equals(c) && c.Equals(num2), lmc.Equals((object)num2));
			num2 = (LongDeccomplex)num;
			Assert.AreEqual(lmc.Equals(c) && num2.Equals(c), lmc.Equals(num2));
			Assert.AreEqual(lmc.Equals(c) && num2.Equals(c), lmc.Equals((object)num2));
		}
	}

	[TestMethod]
	public void TestInverseTrigonometry()
	{
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		List<byte> bytes = new(1024);
		for (var i = 0; i < 5000; i++)
		{
			var lc = ConstructLongComplex(bytes, random).Log();
			LongDeccomplex lmc = new(lc, MantissaLength);
			var lmc2 = lmc.Asin().Sin();
			var lmc3 = lmc.Acos().Cos();
			var lmc4 = lmc.Atan().Tan();
			Assert.IsLessThanOrEqualTo(LongDecimal.One >> MantissaLength * 7 / 8, (lmc - lmc2).Abs());
			Assert.IsLessThanOrEqualTo(LongDecimal.One >> MantissaLength * 7 / 8, (lmc - lmc3).Abs());
			Assert.IsLessThanOrEqualTo(LongDecimal.One >> MantissaLength * 7 / 8, (lmc - lmc4).Abs());
		}
	}

	[TestMethod]
	public void TestLog()
	{
		Assert.AreEqual(LongDeccomplex.NegativeInfinity, LongDeccomplex.Zero.Log());
		Assert.AreEqual(LongDeccomplex.PositiveInfinity, LongDeccomplex.PositiveInfinity.Log());
		Assert.AreEqual(new(LongDecimal.PositiveInfinity, LongDecimal.Pi), LongDeccomplex.NegativeInfinity.Log());
		Assert.IsTrue(LongDeccomplex.IsNaN(LongDeccomplex.NaN.Log()));
		Assert.AreEqual(LongDeccomplex.Zero, LongDeccomplex.One.Log());
		Assert.AreEqual(new(0, LongDecimal.Pi), LongDeccomplex.NegativeOne.Log());
		Assert.IsLessThanOrEqualTo(LongDecimal.One.Shift(3 - MantissaLength),
			(new LongDeccomplex(0, new LongDecimal(LongDecimal.Pi, MantissaLength) / 2)
			- new LongDeccomplex(0, new LongDecimal(1m, MantissaLength)).Log()).Abs());
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		List<byte> bytes = new(1024);
		for (var i = 0; i < 10000; i++)
		{
			var lc = ConstructLongComplex(bytes, random);
			LongDeccomplex lmc = new(lc, MantissaLength);
			if (lmc.IsNaN())
			{
				Assert.IsTrue(lmc.Log().IsNaN());
				continue;
			}
			var log = lmc.Log();
			var lcLog = lc.Log();
			if (log.IsNaN())
				Assert.IsTrue(lcLog.IsNaN());
			else if (log.IsNegativeInfinity())
				Assert.IsTrue(lcLog.IsNegativeInfinity());
			else if (log.IsPositiveInfinity())
				Assert.IsTrue(lcLog.IsPositiveInfinity());
			else
				Assert.IsLessThanOrEqualTo(LongReal.Max(lcLog.Abs(), 1).Shift(-MantissaLength * 5 / 8),
					(lcLog - (LongComplex)log).Abs());
		}
		for (var i = 0; i < 5000; i++)
		{
			bytes.FillInPlace(random.Next(251), _ => (byte)random.Next(256));
			var baseA = new MpuT(bytes.AsSpan(), RandomOrder());
			bytes.FillInPlace(random.Next(65), _ => (byte)random.Next(256));
			var shiftA = new MpzT(bytes.AsSpan(), RandomOrder());
			var are = new LongDecimal(baseA, MantissaLength).Shift(shiftA);
			bytes.FillInPlace(random.Next(251), _ => (byte)random.Next(256));
			baseA = new MpuT(bytes.AsSpan(), RandomOrder());
			bytes.FillInPlace(random.Next(65), _ => (byte)random.Next(256));
			shiftA = new MpzT(bytes.AsSpan(), RandomOrder());
			var aim = new LongDecimal(baseA, MantissaLength).Shift(shiftA);
			LongDeccomplex a = new(are, aim);
			bytes.FillInPlace(random.Next(251), _ => (byte)random.Next(256));
			var baseB = new MpuT(bytes.AsSpan(), RandomOrder());
			bytes.FillInPlace(random.Next(65), _ => (byte)random.Next(256));
			var shiftB = new MpzT(bytes.AsSpan(), RandomOrder());
			var bre = new LongDecimal(baseB, MantissaLength).Shift(shiftB);
			bytes.FillInPlace(random.Next(251), _ => (byte)random.Next(256));
			baseB = new MpuT(bytes.AsSpan(), RandomOrder());
			bytes.FillInPlace(random.Next(65), _ => (byte)random.Next(256));
			shiftB = new MpzT(bytes.AsSpan(), RandomOrder());
			var bim = new LongDecimal(baseB, MantissaLength).Shift(shiftB);
			LongDeccomplex b = new(bre, bim);
			var logA = a.Log();
			var logB = b.Log();
			var logProd = (a * b).Log();
			var logQuot = (a / b).Log();
			var logAAbs = logA.Abs();
			var logBAbs = logB.Abs();
			Assert.IsLessThanOrEqualTo(logAAbs + logBAbs >> MantissaLength - 3, (logA + logB - logProd).Abs());
			Assert.IsLessThanOrEqualTo(logAAbs + logBAbs >> MantissaLength - 3, (logA - logB - logQuot).Abs());
			var log10A = a.Log10();
			var log10B = b.Log10();
			var log10Prod = (a * b).Log10();
			var log10Quot = (a / b).Log10();
			var log10AAbs = log10A.Abs();
			var log10BAbs = log10B.Abs();
			Assert.IsLessThanOrEqualTo(log10AAbs + log10BAbs >> MantissaLength - 3, (log10A + log10B - log10Prod).Abs());
			Assert.IsLessThanOrEqualTo(log10AAbs + log10BAbs >> MantissaLength - 3, (log10A - log10B - log10Quot).Abs());
		}
		int RandomOrder() => random.Next(2) * 2 - 1;
	}

	[TestMethod]
	public void TestMixedOperators()
	{
		dynamic[] left = [(byte)7, (short)7, (ushort)7, 7, 7u, 7L, 7uL, (MpzT)7, (MpuT)7, 7f, 7d, 7m,
			(UnsignedLongReal)7, (UnsignedLongDecimal)7, (LongReal)7, (LongDecimal)7,
			(Complex)7, (Deccomplex)7, (LongComplex)7, (LongDeccomplex)7];
		dynamic[] right = [(byte)2, (short)2, (ushort)2, 2, 2u, 2L, 2uL, (MpzT)2, (MpuT)2, 2f, 2d, 2m,
			(UnsignedLongReal)2, (UnsignedLongDecimal)2, (LongReal)2, (LongDecimal)2,
			(Complex)2, (Deccomplex)2, (LongComplex)2, (LongDeccomplex)2];
		foreach (var x in left)
		{
			foreach (var y in right)
			{
				Type xtype = x.GetType(), ytype = y.GetType();
				if ((xtype.IsPrimitive || xtype == typeof(decimal)) && (ytype.IsPrimitive || ytype == typeof(decimal))
					|| (xtype == typeof(MpzT) || xtype == typeof(MpuT))
					&& (ytype == typeof(float) || ytype == typeof(double) || ytype == typeof(decimal))
					|| (xtype == typeof(float) || xtype == typeof(double) || xtype == typeof(decimal))
					&& (ytype == typeof(MpzT) || ytype == typeof(MpuT)))
					continue;
				Assert.IsTrue(x + y == 9);
				Assert.IsTrue(x - y == 5);
				Assert.IsTrue(x * y == 14);
				if ((xtype.IsPrimitive || xtype == typeof(MpzT) || xtype == typeof(MpuT)
					|| xtype == typeof(UnsignedLongReal) || xtype == typeof(UnsignedLongDecimal))
					&& (ytype.IsPrimitive || ytype == typeof(MpzT) || ytype == typeof(MpuT)
					|| ytype == typeof(UnsignedLongReal) || ytype == typeof(UnsignedLongDecimal))
					&& !(xtype == typeof(float) || xtype == typeof(double) || xtype == typeof(decimal)
					|| ytype == typeof(float) || ytype == typeof(double) || ytype == typeof(decimal)))
					Assert.IsTrue(x / y == 3);
				else
					Assert.IsTrue(x / y == 3.5);
				if (!xtype.Assembly.FullName!.Contains(nameof(Complex)) && !ytype.Assembly.FullName!.Contains(nameof(Complex)))
				{
					Assert.IsTrue(x % y == 1);
					Assert.IsTrue(x >= y);
					Assert.IsFalse(x <= y);
					Assert.IsTrue(x > y);
					Assert.IsFalse(x < y);
				}
				Assert.IsTrue(x != y);
				Assert.IsFalse(x == y);
			}
		}
	}

	[TestMethod]
	public void TestParse()
	{
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		Assert.AreEqual(new(1m, 2m), LongDeccomplex.Parse("(1, 2)"));
		Assert.AreEqual(new(1.5m, 2m), LongDeccomplex.Parse("(1.5, 2)"));
		Assert.AreEqual(new(-1m, -2m), LongDeccomplex.Parse("(-1, -2)"));
		Assert.AreEqual(new(1m, 2m), LongDeccomplex.Parse("(1e0, 2E0)"));
		Assert.AreEqual(new(1.5m, 2m), LongDeccomplex.Parse("(1.5E0, 2)", NumberStyles.Float, null));
		// грани минимальной длины — ровно 6 символов:
		Assert.AreEqual(new(1m, 2m), LongDeccomplex.Parse("(1, 2)"));
		Assert.AreEqual(new(1.5m, 2m), LongDeccomplex.Parse("(1,5, 2)"));
		Assert.AreEqual(new(1m, 2.5m), LongDeccomplex.Parse("(1, 2,5)"));
		Assert.AreEqual(new(1.5m, 2.5m), LongDeccomplex.Parse("(1,5, 2,5)"));
		Assert.AreEqual(new(1m, 2.3m), LongDeccomplex.Parse("(1, 2,3)"));
		Assert.AreEqual(new(1m, 2m), LongDeccomplex.Parse("( 1, 2)", NumberStyles.Float, null));
		Assert.AreEqual(new(1m, 2m), LongDeccomplex.Parse("(1, 2 )", NumberStyles.Float, null));
		Assert.AreEqual(new(1m, 2m), LongDeccomplex.Parse("(1 , 2)", NumberStyles.Float, null));
		Assert.ThrowsExactly<FormatException>(() => LongDeccomplex.Parse("( 1, 2)", NumberStyles.None, null));
		Assert.ThrowsExactly<FormatException>(() => LongDeccomplex.Parse("(1,  2)", NumberStyles.None, null));
		Assert.ThrowsExactly<FormatException>(() => LongDeccomplex.Parse("(1, 2) ", NumberStyles.None, null));
		Assert.IsTrue(LongDeccomplex.Parse(LongDeccomplex.NaN.ToString()).IsNaN());
		Assert.IsTrue(LongDeccomplex.Parse(LongDeccomplex.PositiveInfinity.ToString()).IsPositiveInfinity());
		Assert.IsTrue(LongDeccomplex.Parse(LongDeccomplex.NegativeInfinity.ToString()).IsNegativeInfinity());
		LongDeccomplex[] edgeCases = [LongDeccomplex.PositiveInfinity, LongDeccomplex.NegativeInfinity,
			new(0m, 0m), new(1m, 0m), new(0m, 1m)];
		foreach (var z in edgeCases)
			Assert.AreEqual(z, LongDeccomplex.Parse(z.ToString()));
		Assert.ThrowsExactly<FormatException>(() => LongDeccomplex.Parse(""));
		Assert.ThrowsExactly<FormatException>(() => LongDeccomplex.Parse(" "));
		Assert.ThrowsExactly<FormatException>(() => LongDeccomplex.Parse("("));
		Assert.ThrowsExactly<FormatException>(() => LongDeccomplex.Parse("()"));
		Assert.ThrowsExactly<FormatException>(() => LongDeccomplex.Parse("(1)"));
		Assert.ThrowsExactly<FormatException>(() => LongDeccomplex.Parse("(1,)"));
		Assert.ThrowsExactly<FormatException>(() => LongDeccomplex.Parse("(,2)"));
		Assert.ThrowsExactly<FormatException>(() => LongDeccomplex.Parse("(1, )"));
		Assert.ThrowsExactly<FormatException>(() => LongDeccomplex.Parse("(1, 2"));
		Assert.ThrowsExactly<FormatException>(() => LongDeccomplex.Parse("1, 2)"));
		Assert.ThrowsExactly<FormatException>(() => LongDeccomplex.Parse("(1,2)"));
		Assert.ThrowsExactly<FormatException>(() => LongDeccomplex.Parse("(1, 2, 3)"));
		Assert.ThrowsExactly<FormatException>(() => LongDeccomplex.Parse("(1, 2, 3, 4)"));
		Assert.ThrowsExactly<FormatException>(() => LongDeccomplex.Parse("(1.5.2, 2)"));
		Assert.ThrowsExactly<FormatException>(() => LongDeccomplex.Parse("(1E, 2)"));
		Assert.ThrowsExactly<FormatException>(() => LongDeccomplex.Parse("(1, E2)"));
		Assert.ThrowsExactly<FormatException>(() => LongDeccomplex.Parse("(1, 2)x"));
		Assert.ThrowsExactly<FormatException>(() => LongDeccomplex.Parse("x(1, 2)"));
		Assert.ThrowsExactly<FormatException>(() => LongDeccomplex.Parse("(1E, 2)"));
		var huge = $"(1E{new string('9', 30)}, 2)";
		Assert.AreEqual(new(new LongDecimal(1) << MpuT.Parse(new string('9', 30)), 2m), LongDeccomplex.Parse(huge));
		List<byte> bytes = new(1024);
		for (var i = 0; i < 10000; i++)
		{
			bytes.FillInPlace(random.Next(251), _ => (byte)random.Next(256));
			var @base = new MpuT(bytes.AsSpan(), RandomOrder());
			bytes.FillInPlace(random.Next(MantissaLength / 8 + 1), _ => (byte)random.Next(256));
			var shift = new MpuT(bytes.AsSpan(), RandomOrder());
			var lr = new LongReal(@base, MantissaLength).Shift(shift);
			bytes.FillInPlace(random.Next(251), _ => (byte)random.Next(256));
			@base = new MpuT(bytes.AsSpan(), RandomOrder());
			bytes.FillInPlace(random.Next(MantissaLength / 8 + 1), _ => (byte)random.Next(256));
			shift = new MpuT(bytes.AsSpan(), RandomOrder());
			var lr2 = new LongReal(@base, MantissaLength).Shift(shift);
			LongDeccomplex lmc = new(lr, lr2);
			var lmc2 = LongDeccomplex.Parse(lmc.ToString("G" + MantissaLength));
			Assert.IsTrue(lmc.IsNaN() && lmc2.IsNaN() || lmc.Equals(lmc2));
		}
		int RandomOrder() => random.Next(2) * 2 - 1;
	}

	[TestMethod]
	public void TestPower()
	{
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		var complexThree = new LongDeccomplex(3d, 0);
		Assert.AreEqual(LongDeccomplex.One, complexThree.Power(LongDeccomplex.Zero));
		Assert.AreEqual(LongDeccomplex.PositiveInfinity, complexThree.Power(LongDeccomplex.PositiveInfinity));
		Assert.AreEqual(LongDeccomplex.Zero, complexThree.Power(LongDeccomplex.NegativeInfinity));
		Assert.IsTrue(LongDeccomplex.IsNaN(complexThree.Power(LongDeccomplex.NaN)));
		Assert.AreEqual(complexThree, complexThree.Power(LongDeccomplex.One));
		List<byte> bytes = new(1024);
		for (var i = 0; i < 3000; i++)
		{
			var lc = ConstructLongComplex(bytes, random).Log();
			LongDeccomplex lmc = new(lc, MantissaLength);
			if (LongDeccomplex.IsNaN(lmc))
				Assert.IsTrue(LongDeccomplex.IsNaN(complexThree.Power(lmc)));
			else
			{
				var pow = lmc.Power(37);
				var ln = lmc.Log();
				var pow2 = (ln * 37).Exp();
				var powLn = pow.Abs().Log();
				Assert.IsLessThanOrEqualTo(LongDecimal.Max(powLn, 1d).Shift(-MantissaLength * 3 / 4),
					(powLn - pow2.Abs().Log()).Abs());
				pow = complexThree.Power(ln) * complexThree.Power(-ln);
				powLn = pow.Abs().Log();
				Assert.IsLessThanOrEqualTo(LongDecimal.Max(powLn, 1d).Shift(-MantissaLength * 3 / 4), powLn.Abs());
				pow = lmc.Power(LongDeccomplex.E).Conjugate();
				pow2 = lmc.Conjugate().Power(LongDeccomplex.E);
				powLn = pow.Abs().Log();
				Assert.IsLessThanOrEqualTo(LongDecimal.Max(powLn, 1d).Shift(-MantissaLength * 3 / 4),
					(powLn - pow2.Abs().Log()).Abs());
			}
		}
	}

	[TestMethod]
	public void TestReciproc()
	{
		Assert.AreEqual(LongDeccomplex.PositiveInfinity, LongDeccomplex.Zero.Reciproc());
		Assert.AreEqual(LongDeccomplex.Zero, LongDeccomplex.PositiveInfinity.Reciproc());
		Assert.AreEqual(LongDeccomplex.Zero, LongDeccomplex.NegativeInfinity.Reciproc());
		Assert.IsTrue(LongDeccomplex.NaN.Reciproc().IsNaN());
		Assert.AreEqual(LongDeccomplex.One, LongDeccomplex.One.Reciproc());
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		List<byte> bytes = new(1024);
		for (var i = 0; i < 1000000; i++)
		{
			bytes.FillInPlace(random.Next(251), _ => (byte)random.Next(256));
			var @base = new MpzT(bytes.AsSpan(), RandomOrder());
			bytes.FillInPlace(random.Next(65), _ => (byte)random.Next(256));
			var shift = new MpzT(bytes.AsSpan(), RandomOrder());
			var lm = new LongDecimal(@base, MantissaLength).Shift(shift);
			bytes.FillInPlace(random.Next(251), _ => (byte)random.Next(256));
			@base = new MpzT(bytes.AsSpan(), RandomOrder());
			bytes.FillInPlace(random.Next(65), _ => (byte)random.Next(256));
			shift = new MpzT(bytes.AsSpan(), RandomOrder());
			var lm2 = new LongDecimal(@base, MantissaLength).Shift(shift);
			LongDeccomplex lmc = new(lm, lm2);
			var lmc2 = 1 / lmc.Reciproc();
			Assert.IsLessThanOrEqualTo(lmc.Abs() >> MantissaLength - 1, (lmc - lmc2).Abs());
		}
		int RandomOrder() => random.Next(2) * 2 - 1;
	}

	[TestMethod]
	public void TestShifts()
	{
		Assert.AreEqual(LongDeccomplex.Zero, LongDeccomplex.Zero << 3);
		Assert.AreEqual(LongDeccomplex.PositiveInfinity, LongDeccomplex.PositiveInfinity << 3);
		Assert.AreEqual(LongDeccomplex.NegativeInfinity, LongDeccomplex.NegativeInfinity << 3);
		Assert.IsTrue(LongDeccomplex.IsNaN(LongDeccomplex.NaN << 3));
		Assert.AreEqual(LongDeccomplex.Zero, LongDeccomplex.Zero >> 3);
		Assert.AreEqual(LongDeccomplex.PositiveInfinity, LongDeccomplex.PositiveInfinity >> 3);
		Assert.AreEqual(LongDeccomplex.NegativeInfinity, LongDeccomplex.NegativeInfinity >> 3);
		Assert.IsTrue(LongDeccomplex.IsNaN(LongDeccomplex.NaN >> 3));
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		List<byte> bytes = new(1024);
		for (var i = 0; i < 100000; i++)
		{
			bytes.FillInPlace(random.Next(251), _ => (byte)random.Next(256));
			var @base = new MpuT(bytes.AsSpan(), RandomOrder());
			bytes.FillInPlace(random.Next(5), _ => (byte)random.Next(256));
			if (random.Next(2) == 0)
				bytes.Resize(4);
			else
				bytes.ResizeLeft(4);
			var shift = BitConverter.ToInt32(bytes.AsSpan());
			var lr = new LongReal(@base, MantissaLength).Shift(shift);
			bytes.FillInPlace(random.Next(251), _ => (byte)random.Next(256));
			@base = new MpuT(bytes.AsSpan(), RandomOrder());
			bytes.FillInPlace(random.Next(5), _ => (byte)random.Next(256));
			if (random.Next(2) == 0)
				bytes.Resize(4);
			else
				bytes.ResizeLeft(4);
			shift = BitConverter.ToInt32(bytes.AsSpan());
			var lr2 = new LongReal(@base, MantissaLength).Shift(shift);
			LongDeccomplex lmc = new(lr, lr2);
			var shiftAmount = random.Next(257);
			if (lmc.IsNaN())
			{
				Assert.IsTrue((lmc << shiftAmount).IsNaN());
				Assert.IsTrue((lmc << (UnsignedLongDecimal)shiftAmount).IsNaN());
				Assert.IsTrue((lmc >> shiftAmount).IsNaN());
				Assert.IsTrue((lmc >> (UnsignedLongDecimal)shiftAmount).IsNaN());
			}
			else
			{
				Assert.AreEqual(lmc * LongDecimal.Power(10, shiftAmount), lmc << shiftAmount);
				Assert.AreEqual(lmc * LongDecimal.Power(10, shiftAmount), lmc << (UnsignedLongDecimal)shiftAmount);
				Assert.AreEqual(lmc / LongDecimal.Power(10, shiftAmount), lmc >> shiftAmount);
				Assert.AreEqual(lmc / LongDecimal.Power(10, shiftAmount), lmc >> (UnsignedLongDecimal)shiftAmount);
			}
		}
		int RandomOrder() => random.Next(2) * 2 - 1;
	}

	[TestMethod]
	public void TestSqrt()
	{
		Assert.AreEqual(LongDeccomplex.Zero, LongDeccomplex.Zero.Sqrt());
		Assert.AreEqual(LongDeccomplex.PositiveInfinity, LongDeccomplex.PositiveInfinity.Sqrt());
		Assert.IsTrue(LongDeccomplex.NegativeInfinity.Sqrt().IsNaN());
		Assert.IsTrue(LongDeccomplex.NaN.Sqrt().IsNaN());
		Assert.AreEqual(LongDeccomplex.One, LongDeccomplex.One.Sqrt());
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		List<byte> bytes = new(1024);
		for (var i = 0; i < 100000; i++)
		{
			bytes.FillInPlace(random.Next(251), _ => (byte)random.Next(256));
			var @base = new MpuT(bytes.AsSpan(), RandomOrder());
			bytes.FillInPlace(random.Next(5), _ => (byte)random.Next(256));
			if (random.Next(2) == 0)
				bytes.Resize(4);
			else
				bytes.ResizeLeft(4);
			var shift = BitConverter.ToInt32(bytes.AsSpan());
			var lm = new LongDecimal(@base, MantissaLength).Shift(shift);
			bytes.FillInPlace(random.Next(251), _ => (byte)random.Next(256));
			@base = new MpuT(bytes.AsSpan(), RandomOrder());
			bytes.FillInPlace(random.Next(5), _ => (byte)random.Next(256));
			if (random.Next(2) == 0)
				bytes.Resize(4);
			else
				bytes.ResizeLeft(4);
			shift = BitConverter.ToInt32(bytes.AsSpan());
			var lm2 = new LongDecimal(@base, MantissaLength).Shift(shift);
			LongDeccomplex lmc = new(lm, lm2);
			var sqrt = lmc.Sqrt();
			Assert.IsLessThanOrEqualTo((sqrt * sqrt >> MantissaLength / 2).Abs(), (sqrt * sqrt - lmc).Abs());
			Assert.IsLessThanOrEqualTo((lmc >> MantissaLength / 2).Abs(), (sqrt * sqrt - lmc).Abs());
		}
		int RandomOrder() => random.Next(2) * 2 - 1;
	}

	[TestMethod]
	public void TestToByteArray()
	{
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		List<byte> bytes = new(1024);
		for (var i = 0; i < 250000; i++)
		{
			bytes.FillInPlace(random.Next(1000), _ => (byte)random.Next(256));
			var order = RandomOrder();
			if (order < 0)
				bytes.Resize(Max(bytes.FindLastIndex(x => x != 0), 0) + 1);
			else
				bytes.ResizeLeft(Max(bytes.Length, 1) - Max(bytes.FindIndex(x => x != 0), 0));
			var mantissaLength = random.Next(30, Max((int)Ceiling(bytes.Length * Log10(256)), 30));
			var switcher = random.Next(1000);
			LongDecimal lm = switcher switch
			{
				0 => new(0d, mantissaLength),
				1 => new(double.PositiveInfinity, mantissaLength),
				2 => new(double.NegativeInfinity, mantissaLength),
				3 => new(double.NaN, mantissaLength),
				4 => new(double.NegativeZero, mantissaLength),
				_ => new(bytes.AsSpan(), order, mantissaLength),
			};
			bytes.FillInPlace(random.Next(1000), _ => (byte)random.Next(256));
			if (order < 0)
				bytes.Resize(Max(bytes.FindLastIndex(x => x != 0), 0) + 1);
			else
				bytes.ResizeLeft(Max(bytes.Length, 1) - Max(bytes.FindIndex(x => x != 0), 0));
			switcher = random.Next(1000);
			LongDecimal lm2 = switcher switch
			{
				0 => new(0d, mantissaLength),
				1 => new(double.PositiveInfinity, mantissaLength),
				2 => new(double.NegativeInfinity, mantissaLength),
				3 => new(double.NaN, mantissaLength),
				4 => new(double.NegativeZero, mantissaLength),
				_ => new(bytes.AsSpan(), order, mantissaLength),
			};
			LongDeccomplex lmc = new(lm, lm2);
			LongDeccomplex lmc2 = new(lmc.ToByteArray(order), order);
			Assert.IsTrue(lmc.IsNaN() && lmc2.IsNaN() || lmc.Equals(lmc2));
		}
		int RandomOrder() => random.Next(2) * 2 - 1;
	}

	[TestMethod]
	public void TestToString()
	{
		CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
		LongDeccomplex complex = new(new LongReal(1).Shift(0), new LongReal(2).Shift(0));
		Assert.AreEqual("(1E+0, 2E+0)", complex.ToString("E6"));
		complex = new(new LongReal(1.5m), new LongReal(-2.5m));
		Assert.AreEqual("(1.5E+0, -2.5E+0)", complex.ToString("E6"));
		complex = new(new LongReal(3).Shift(3), new LongReal(5).Shift(-2));
		Assert.AreEqual("(2.4E+1, 1.25E+0)", complex.ToString("E6"));
		// нулевые и знаковые края компонентов:
		complex = new(new LongReal(-3), new LongReal(0));
		Assert.AreEqual("(-3E+0, 0)", complex.ToString("E6"));
		complex = new(new LongReal(0), new LongReal(-1));
		Assert.AreEqual("(0, -1E+0)", complex.ToString("E6"));
		// округление в обеих частях с разными форматами:
		// 123·2^50 ≈ 1.38485688E+17, 2^100 ≈ 1.2676506E+30
		complex = new(new LongReal(123).Shift(50), new LongReal(1).Shift(100));
		Assert.AreEqual("(1.384857E+17, 1.267651E+30)", complex.ToString("E6"));
		// канон нуля и спецзначений — здесь фиксируется решение о формате:
		Assert.AreEqual("(0, 0)", new LongDeccomplex(0m, 0m).ToString());
		Assert.AreEqual("(NaN, 0)", LongDeccomplex.NaN.ToString());
		Assert.AreEqual("(0, NaN)", new LongDeccomplex(new LongReal(0), LongDecimal.NaN).ToString());
		Assert.AreEqual("(Infinity, 0)", LongDeccomplex.PositiveInfinity.ToString());
		Assert.AreEqual("(Infinity, -Infinity)",
			new LongDeccomplex(LongDecimal.PositiveInfinity, LongDecimal.NegativeInfinity).ToString());
		// гигантская экспонента: ожидание собирается из скалярного золотого вывода —
		// это гарантирует согласованность скалярного и комплексного форматеров
		var power = new MpzT(77).Power(77);
		complex = new(new LongReal(1).Shift(power), new LongReal(1).Shift(-power));
		var expected = "(" + new LongReal(1).Shift(power).ToString("E6") + ", "
						 + new LongReal(1).Shift(-power).ToString("E6") + ")";
		Assert.AreEqual(expected, complex.ToString("E6"));
		foreach (var (number, format, en, ru, de) in CultureTestData())
		{
			Assert.AreEqual(en, number.ToString(format, CultureInfo.GetCultureInfo("en-US")));
			Assert.AreEqual(ru, number.ToString(format, CultureInfo.GetCultureInfo("ru-RU")));
			Assert.AreEqual(de, number.ToString(format, CultureInfo.GetCultureInfo("de-DE")));
		}
	}

	private static G.IEnumerable<(LongDeccomplex number, string format, string en, string ru, string de)> CultureTestData()
	{
		yield return (new(new LongReal(15L).Shift(12), new LongReal(2)), "F2",
			"(61440.00, 2.00)", "(61440,00, 2,00)", "(61440,00, 2,00)");
		yield return (new(new LongReal(-987L).Shift(-8), new LongReal(-1)), "E3",
			"(-3.855E+0, -1E+0)", "(-3,855E+0, -1E+0)", "(-3,855E+0, -1E+0)");
		yield return (new(new LongReal(123456.789m), new LongReal(1.5m)), "N5",
			"(123456.78900, 1.50000)", "(123456,78900, 1,50000)", "(123456,78900, 1,50000)");
		yield return (new(new LongReal(1.23456789e-4m), new LongReal(2.5e-3m)), "F6",
			"(0.000123, 0.0025)", "(0,000123, 0,0025)", "(0,000123, 0,0025)");
	}

	[TestMethod]
	public void TestTrigonometry()
	{
		var random = Lock(lockObj, () => new Random(Global.random.Next()));
		Assert.AreEqual(0, LongDeccomplex.Zero.Sin());
		Assert.AreEqual(1, (LongDeccomplex.Pi / 2).Sin());
		Assert.AreEqual(0, LongDeccomplex.Pi.Sin());
		Assert.AreEqual(-1, (3 * LongDeccomplex.Pi / 2).Sin());
		Assert.AreEqual(0, (LongDeccomplex.Pi * 2).Sin());
		Assert.AreEqual(-1, (-LongDeccomplex.Pi / 2).Sin());
		Assert.AreEqual(0, (-LongDeccomplex.Pi).Sin());
		Assert.AreEqual(1, (-3 * LongDeccomplex.Pi / 2).Sin());
		Assert.AreEqual(0, (-LongDeccomplex.Pi * 2).Sin());
		Assert.IsTrue(LongDeccomplex.PositiveInfinity.Sin().IsNaN());
		Assert.IsTrue(LongDeccomplex.NegativeInfinity.Sin().IsNaN());
		Assert.IsTrue(LongDeccomplex.NaN.Sin().IsNaN());
		Assert.AreEqual(1, LongDeccomplex.Zero.Cos());
		Assert.AreEqual(0, (LongDeccomplex.Pi / 2).Cos());
		Assert.AreEqual(-1, LongDeccomplex.Pi.Cos());
		Assert.AreEqual(0, (3 * LongDeccomplex.Pi / 2).Cos());
		Assert.AreEqual(1, (LongDeccomplex.Pi * 2).Cos());
		Assert.AreEqual(0, (-LongDeccomplex.Pi / 2).Cos());
		Assert.AreEqual(-1, (-LongDeccomplex.Pi).Cos());
		Assert.AreEqual(0, (-3 * LongDeccomplex.Pi / 2).Cos());
		Assert.AreEqual(1, (-LongDeccomplex.Pi * 2).Cos());
		Assert.IsTrue(LongDeccomplex.PositiveInfinity.Cos().IsNaN());
		Assert.IsTrue(LongDeccomplex.NegativeInfinity.Cos().IsNaN());
		Assert.IsTrue(LongDeccomplex.NaN.Cos().IsNaN());
		List<byte> bytes = new(1024);
		for (var i = 0; i < 5000; i++)
		{
			var lc = ConstructLongComplex(bytes, random).Log();
			LongDeccomplex lmc = new(lc, MantissaLength);
			if (lmc.IsNaN())
			{
				Assert.IsTrue(lmc.Sin().IsNaN());
				Assert.IsTrue(lmc.Cos().IsNaN());
				Assert.IsTrue(lmc.Tan().IsNaN());
			}
			else
			{
				Assert.IsLessThanOrEqualTo(LongReal.One.Shift(-MantissaLength * 5 / 8),
					(lc.Sin() - (LongComplex)lmc.Sin()).Abs());
				Assert.IsLessThanOrEqualTo(LongReal.One.Shift(-MantissaLength * 5 / 8),
					(lc.Cos() - (LongComplex)lmc.Cos()).Abs());
				Assert.IsLessThanOrEqualTo(LongReal.Max(lc.Tan().Abs(), 1).Shift(-MantissaLength * 5 / 8),
					(lc.Tan() - (LongComplex)lmc.Tan()).Abs());
			}
		}
	}
}
