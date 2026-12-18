# Tomatoes and Pumpkins

[한국어](README.ko.md)

![토마토와 호박만 파는 상태](image.png)

* The store sells only tomatoes and pumpkins.
* The store is still at its smallest size.
* The only control-flow statement available is `while`.
* It's hard to write efficient code at this stage.

**The result is semi-automatic.**   
I click the play button for each script on the left.   
Sometimes I move the robot myself.   
Both chores take effort, so this is where I settled for now.

I hope to earn enough here to write more efficient code at the next stage.

## Scripts I Wrote

* **Deliver 1 Tomato and 2 Pumpkins** requests one tomato and two pumpkins, waits for the delivery, and picks up the items.
* **Deliver 3 Tomatoes** requests three tomatoes, waits for the delivery, and picks them up.
* **Take the Order First** goes to the register and takes an order.
* **Bag 1 Tomato** assumes the robot is carrying one tomato, goes to the basket, and puts it in.
* **Bag 2 Tomatoes** does the same for two tomatoes.
* **Bag 1 Pumpkin** assumes the robot is carrying one pumpkin, goes to the basket, and puts it in.
* **Bag 2 Pumpkins** does the same for two pumpkins.

## How I Wrote the Code

I couldn't read the robot's position or use an `if` statement.   
To take an order, I sent the robot to the upper-right corner, then moved it left and down.   
The other scripts follow much the same pattern.

```
robot.Move(Direction.Right);
robot.Move(Direction.Right);
robot.Move(Direction.Right);
robot.Move(Direction.Left);
robot.Move(Direction.Down);

Order order = null;
while (order == null)
{
    order = robot.TakeOrder();
}
```

[(Next) 03. Tomato+Pumpkin (auto)](../03.%20Tomato+Pumpkin%20%28auto%29/README.md)
