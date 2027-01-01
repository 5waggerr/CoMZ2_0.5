using System;
using UnityEngine;

public class DampedVibration
{
	private const float e = (float)Math.E;

	private float m_A;

	private float m_beta;

	private float m_omega;

	private float m_alpha;

	// 0xa74d4
	public void SetParameter(float A, float beta, float omega, float alpha)
	{
		m_A = A;
		m_beta = beta;
		m_omega = omega;
		m_alpha = alpha;
	}

	// 0xa7554
	public float CalculateDistance(float time)
	{
		return m_A * Mathf.Pow((float)Math.E, (0f - m_beta) * time) * Mathf.Cos(m_omega * time + m_alpha);
	}

	// 0xa7630
	public float CalculateZeroTime(int n)
	{
		float f = m_alpha / (float)Math.PI - 0.5f;
		int num = ((!(m_omega > 0f)) ? (Mathf.FloorToInt(f) - (n - 1)) : (Mathf.CeilToInt(f) + n - 1));
		return ((float)(num * 2 + 1) * ((float)Math.PI / 2f) - m_alpha) / m_omega;
	}
}
