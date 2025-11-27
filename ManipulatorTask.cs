using NUnit.Framework;
using System;
using System.Data;
using static Manipulation.Manipulator;

namespace Manipulation;

public static class ManipulatorTask
{
	/// <summary>
	/// Возвращает массив углов (shoulder, elbow, wrist),
	/// необходимых для приведения эффектора манипулятора в точку x и y 
	/// с углом между последним суставом и горизонталью, равному alpha (в радианах)
	/// См. чертеж manipulator.png!
	/// </summary>
	public static double[] MoveManipulatorTo(double x, double y, double alpha)
	{
		var wrictX = x + Palm * Math.Cos(Math.PI - alpha);
		var wrictY = y + Palm * Math.Sin(Math.PI - alpha);

		var lengthStartToWrist = Math.Sqrt(wrictX * wrictX + wrictY * wrictY);
		var elbow = TriangleTask.GetABAngle(UpperArm, Forearm, lengthStartToWrist);

		var wristShoulderElbowAngle = TriangleTask.GetABAngle(UpperArm, lengthStartToWrist, Forearm);
		var wristShoulderOxAngle = Math.Atan2(wrictY, wrictX);
        var shoulder = wristShoulderElbowAngle + wristShoulderOxAngle;

		var wrist = -alpha - shoulder - elbow;

        if (double.IsNaN(shoulder) || double.IsNaN(elbow) || double.IsNaN(wrist))
            return new[] { double.NaN, double.NaN, double.NaN };

        return new[] { shoulder, elbow, wrist };
	}
}

[TestFixture]
public class ManipulatorTask_Tests
{
	[Test]
	public void TestMoveManipulatorTo()
	{
		var random= new Random();
		var maxLength = UpperArm + Forearm + Palm;

        for (int i = 0; i < 20; i++)
		{
            var x = random.NextDouble() * maxLength * 2 - maxLength* 2;
            var y = random.NextDouble() * maxLength * 2 - maxLength * 2;

            var alpha = random.NextDouble() * 2 * Math.PI - Math.PI;

            var angles = ManipulatorTask.MoveManipulatorTo(x, y, alpha);

            if (!double.IsNaN(angles[0]))
            {
                var realAngles = AnglesToCoordinatesTask.GetJointPositions(angles[0], angles[1], angles[2]);

                var realX = realAngles[2].X;
                var realY = realAngles[2].Y;
                Assert.That(realX, Is.EqualTo(x).Within(1e-5));
                Assert.That(realY, Is.EqualTo(y).Within(1e-5));
            }
        }
	}
}