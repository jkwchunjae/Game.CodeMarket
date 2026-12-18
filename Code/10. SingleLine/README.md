# Refactoring the Shelves for One-Way Traffic

[한국어](README.ko.md)

I wanted to optimize the layout to make room for more daisies.   
I made all routes one-way,   
and hardcoded parts of the layout.

![6등](image-2.png)

![가게 구조](image-3.png)

## Making the Entire Layout One-Way

The goal is to fit as many daisies as I can.   
The more efficiently I arrange the store, the more daisies I can fit.

### Matching Registers to Entrances

With three entrances and five registers, customer paths would cross.   
Eventually, some customers could no longer reach a checkout.   
My robots would wait indefinitely.   
I paired each entrance with one register.

### Removing the Vending Machines

The vending machines made delivery robots cross paths with customers.   
I removed them.   
That included the coffee machine, which hadn't caused any routing problems.

### Using One Shelf per Product

Seasonal products can get sudden surges in demand.   
I'd been keeping two shelves for each, but I cut back to one   
to save space.

The delivery robot now orders seasonal stock even if some is still on the shelf.   
After unloading the truck, the robot takes the items over to see what fits.   
For seasonal products, it tries taking three extra units.

## Speeding Up Pathfinding

I had been finding paths with breadth-first search (BFS)   
and caching the results.   
Computing paths still took time.

Could I calculate them ahead of time?

### Floyd–Warshall

I'd done something similar in Excel.   
I filled in the data with the Floyd–Warshall algorithm   
and implemented pathfinding using spreadsheet formulas alone.

This time I leaned on AI.   
I drew the store layout in Excel, and AI connected the coordinates   
and ran the algorithm to produce a lookup table.

The [PathManager.linq](PathManager.linq) implementation hardcodes the entire lookup table.

![가계 구조도](image-5.png)

## Simplifying the Robot Code

I simplified the delivery and serving robots to make them more reliable.   
I removed the half-finished optimizations and kept the straightforward logic.

## What I Might Try Next

I could fill out-of-season shelf space with daisies.   
In winter, I could put away the spring, summer, and fall shelves   
and fit 10 more daisies in their places.

I'd have to do it all by hand, but I'm close enough to fifth place to give it a try.   
It feels a little like cheating,   
though an in-game day lasts long enough that it might be feasible.

[(Prev) 09. ChristmasTree](../09.%20ChristmasTree/README.md)   
[(Next) 11. Optimization](../11.%20Optimization/README.md)
