using System;
using System.IO;

public class Matrix
{
	private double[,] m_data;

	// 0x42798
	public int Row
	{
		get
		{
			return m_data.GetLength(0);
		}
	}

	// 0x427dc
	public int Col
	{
		get
		{
			return m_data.GetLength(1);
		}
	}

	public double this[int row, int col]
	{
		// 0x42820
		get
		{
			return m_data[row, col];
		}
		// 0x428bc
		set
		{
			m_data[row, col] = value;
		}
	}

	// 0x42394
	public Matrix(int row)
	{
		m_data = new double[row, row];
	}

	// 0x423ec
	public Matrix(int row, int col)
	{
		m_data = new double[row, col];
	}

	// 0x42448
	public Matrix(Matrix m)
	{
		int row = m.Row;
		int col = m.Col;
		m_data = new double[row, col];
		for (int i = 0; i < row; i++)
		{
			for (int j = 0; j < col; j++)
			{
				m_data[i, j] = m.m_data[i, j];
			}
		}
	}

	// 0x425ac
	public void SetUnit()
	{
		for (int i = 0; i < m_data.GetLength(0); i++)
		{
			for (int j = 0; j < m_data.GetLength(1); j++)
			{
				m_data[i, j] = ((i == j) ? 1 : 0);
			}
		}
	}

	// 0x426b8
	public void SetValue(double d)
	{
		for (int i = 0; i < m_data.GetLength(0); i++)
		{
			for (int j = 0; j < m_data.GetLength(1); j++)
			{
				m_data[i, j] = d;
			}
		}
	}

	// 0x42964
	public Matrix Exchange(int i, int j)
	{
		for (int k = 0; k < Col; k++)
		{
			double num = m_data[i, k];
			m_data[i, k] = m_data[j, k];
			m_data[j, k] = num;
		}
		return this;
	}

	// 0x42af0
	private Matrix Multiple(int index, double mul)
	{
		for (int i = 0; i < Col; i++)
		{
			m_data[index, i] *= mul;
		}
		return this;
	}

	// 0x42bac
	private Matrix MultipleAdd(int index, int src, double mul)
	{
		for (int i = 0; i < Col; i++)
		{
			m_data[index, i] += m_data[src, i] * mul;
		}
		return this;
	}

	// 0x42cbc
	public Matrix Transpose()
	{
		Matrix matrix = new Matrix(Col, Row);
		for (int i = 0; i < Row; i++)
		{
			for (int j = 0; j < Col; j++)
			{
				matrix.m_data[j, i] = m_data[i, j];
			}
		}
		return matrix;
	}

	// 0x42e14
	private int Pivot(int row)
	{
		int num = row;
		for (int i = row + 1; i < Row; i++)
		{
			if (m_data[i, row] > m_data[num, row])
			{
				num = i;
			}
		}
		return num;
	}

	// 0x42f18
	public Matrix Inverse()
	{
		if (Row != Col)
		{
			throw new Exception("??????????????????");
		}
		StreamWriter streamWriter = new StreamWriter("..\\annex\\close_matrix.txt");
		Matrix matrix = new Matrix(this);
		Matrix matrix2 = new Matrix(Row);
		matrix2.SetUnit();
		for (int i = 0; i < Row; i++)
		{
			int num = matrix.Pivot(i);
			if (matrix.m_data[num, i] == 0.0)
			{
				throw new Exception("??????????????????????????0,");
			}
			if (num != i)
			{
				matrix.Exchange(i, num);
				matrix2.Exchange(i, num);
			}
			matrix2.Multiple(i, 1.0 / matrix.m_data[i, i]);
			matrix.Multiple(i, 1.0 / matrix.m_data[i, i]);
			for (int j = i + 1; j < Row; j++)
			{
				matrix.MultipleAdd(j, i, (0.0 - matrix.m_data[j, i]) / matrix.m_data[i, i]);
			}
			streamWriter.WriteLine("tmp=\r\n" + matrix);
			streamWriter.WriteLine("ret=\r\n" + matrix2);
		}
		streamWriter.WriteLine("**=\r\n" + this * matrix2);
		for (int num2 = Row - 1; num2 > 0; num2--)
		{
			for (int num3 = num2 - 1; num3 >= 0; num3--)
			{
				double mul = (0.0 - matrix.m_data[num3, num2]) / matrix.m_data[num2, num2];
				matrix.MultipleAdd(num3, num2, mul);
				matrix2.MultipleAdd(num3, num2, mul);
			}
		}
		streamWriter.WriteLine("tmp=\r\n" + matrix);
		streamWriter.WriteLine("ret=\r\n" + matrix2);
		streamWriter.WriteLine("***=\r\n" + this * matrix2);
		streamWriter.Close();
		return matrix2;
	}

	// 0x43604
	public bool IsSquare()
	{
		return Row == Col;
	}

	// 0x43658
	public bool IsSymmetric()
	{
		if (Row != Col)
		{
			return false;
		}
		for (int i = 0; i < Row; i++)
		{
			for (int j = i + 1; j < Col; j++)
			{
				if (m_data[i, j] != m_data[j, i])
				{
					return false;
				}
			}
		}
		return true;
	}

	// 0x437a0
	public double ToDouble()
	{
		return m_data[0, 0];
	}

	// 0x43834
	public override string ToString()
	{
		string text = string.Empty;
		for (int i = 0; i < Row; i++)
		{
			for (int j = 0; j < Col; j++)
			{
				text += string.Format("{0} ", m_data[i, j]);
			}
			text += "\r\n";
		}
		return text;
	}

	// 0x43974
	public static Matrix operator +(Matrix lhs, Matrix rhs)
	{
		if (lhs.Row != rhs.Row)
		{
			throw new Exception("????????????????????????");
		}
		if (lhs.Col != rhs.Col)
		{
			throw new Exception("????????????????????????");
		}
		int row = lhs.Row;
		int col = lhs.Col;
		Matrix matrix = new Matrix(row, col);
		for (int i = 0; i < row; i++)
		{
			for (int j = 0; j < col; j++)
			{
				matrix.m_data[i, j] = lhs.m_data[i, j] + rhs.m_data[i, j];
			}
		}
		return matrix;
	}

	// 0x43c00
	public static Matrix operator -(Matrix lhs, Matrix rhs)
	{
		if (lhs.Row != rhs.Row)
		{
			throw new Exception("????????????????????????");
		}
		if (lhs.Col != rhs.Col)
		{
			throw new Exception("????????????????????????");
		}
		int row = lhs.Row;
		int col = lhs.Col;
		Matrix matrix = new Matrix(row, col);
		for (int i = 0; i < row; i++)
		{
			for (int j = 0; j < col; j++)
			{
				matrix.m_data[i, j] = lhs.m_data[i, j] - rhs.m_data[i, j];
			}
		}
		return matrix;
	}

	// 0x43e8c
	public static Matrix operator *(Matrix lhs, Matrix rhs)
	{
		if (lhs.Col != rhs.Row)
		{
			throw new Exception("????????????????????????????");
		}
		Matrix matrix = new Matrix(lhs.Row, rhs.Col);
		for (int i = 0; i < lhs.Row; i++)
		{
			for (int j = 0; j < rhs.Col; j++)
			{
				double num = 0.0;
				for (int k = 0; k < lhs.Col; k++)
				{
					num += lhs.m_data[i, k] * rhs.m_data[k, j];
				}
				matrix.m_data[i, j] = num;
			}
		}
		return matrix;
	}

	// 0x44120
	public static Matrix operator /(Matrix lhs, Matrix rhs)
	{
		return lhs * rhs.Inverse();
	}

	// 0x44168
	public static Matrix operator +(Matrix m)
	{
		return new Matrix(m);
	}

	// 0x441b8
	public static Matrix operator -(Matrix m)
	{
		Matrix matrix = new Matrix(m);
		for (int i = 0; i < matrix.Row; i++)
		{
			for (int j = 0; j < matrix.Col; j++)
			{
				matrix.m_data[i, j] = 0.0 - matrix.m_data[i, j];
			}
		}
		return matrix;
	}

	// 0x4430c
	public static Matrix operator *(double d, Matrix m)
	{
		Matrix matrix = new Matrix(m);
		for (int i = 0; i < matrix.Row; i++)
		{
			for (int j = 0; j < matrix.Col; j++)
			{
				matrix.m_data[i, j] *= d;
			}
		}
		return matrix;
	}

	// 0x44498
	public static Matrix operator /(double d, Matrix m)
	{
		return d * m.Inverse();
	}
}
