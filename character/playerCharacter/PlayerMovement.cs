using Godot;
using System;

public partial class PlayerMovement : CharacterBody2D
{
	[Export] float maxSpeed = 300;
	[Export] float acceleration = 1500;

	[Export] float friction = 1200;

	Vector2 axis = Vector2.Zero;



	public override void _PhysicsProcess(double delta)
	{
		axis = getInputAxis();

		if (axis == Vector2.Zero) {
			applyFriction(friction * (float)delta);
		}
		else {
			applyMovement(axis * acceleration * (float)delta);
		}
		MoveAndSlide();
	}

	private void applyFriction(float value)
	{
		if (Velocity.Length() > value)
		{
			Velocity -= Velocity.Normalized() * value;
		} else
		{
			Velocity = Vector2.Zero;
		}
	}

	private void applyMovement(Vector2 movement)
	{
		Velocity += movement;
		Velocity = Velocity.LimitLength(maxSpeed);

	}



	private Vector2 getInputAxis() {
		Vector2 returnAxis = Vector2.Zero;
		returnAxis.X = getIntValueFromAxis("Move_Right") - getIntValueFromAxis("Move_Left");
		returnAxis.Y =  getIntValueFromAxis("Move_Down") - getIntValueFromAxis("Move_Up");
		return returnAxis;
	}

	private int getIntValueFromAxis(String axisName)
	{
		if (Input.IsActionPressed(new StringName(axisName))){
			return 1;
		}
		return 0;
	}


}
 
