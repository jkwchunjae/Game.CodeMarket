# Reworking the Store Automation

[한국어](README.ko.md)

I unlocked the C# features I'd skipped so far.   
I expected to need two robots soon, which made this a good time to rework the code.

## Two Robots in Action!

[Watch on YouTube](https://youtu.be/icKbf24Dzpk?si=tjTNcrCV47Vbvsf3)
![로봇 2개 동작](image-1.png)
![상점 업그레이드](image-3.png)
![서비스 업그레이드](image-4.png)

## Goals

* Make the design easy to expand.
* Route robots through mostly one-way aisles.
* Let the delivery robot request stock without walking up to the displays.

![동선 설계](image-2.png)

## Design

* `StaticData` holds the minimum data to add when a product unlocks,   
  mainly the product list.
* `StoreMap` provides the key locations in the store.
* `PathManager` helps the robots find their way.   
  It represents each cell as a graph node and identifies which cells are reachable.
* The robots have separate checkout and delivery roles.   
  Eventually, one robot will handle deliveries and several robots will serve customers.

## Robot Roles

* **Robot 01 (`ServingRobot`)**   
  Takes orders and fills them.
* **Robot 02 (`DeliveryRobot`)**   
  Restocks the shelves.

## Results

I finished most of the robot logic.

I didn't get to `PathManager` in this pass.   
I'm wrapping up this design here,   
so the next step is to represent the store grid as a graph.

[(Prev) 06. Money, Season](../06.%20Money,%20Season/README.md)   
[(Next) 08. Graph](../08.%20Graph/README.md)
