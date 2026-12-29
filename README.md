# Unity Physics Engine

## Contents
1. [[#Introduction]]
2. [[#Part 1 Collision detection via GJK algorithm]]
	1. [[#Choosing the algorithm]]
	2. [[#Underlying principles]]
		1. [[#Minkowski Difference]]
		2. [[#Support points]]
		3. [[#Building a simplex]]

## Introduction

Greetings, everyone who reads this. My name is Artem, and I am creating this project as an example of my ability to understand and implement complex algorithms. Consider this as an addition to my portfolio.

What I am trying to implement is something I was interested in for a long time: my own physics engine. Surely, there is already implemented version of physics engine in Unity, but I have always wondered how it works behind the scene.

Before beginning, I also must decide what tools among Unity toolkit I can use. With the goal of understanding underlying principles of physics engines in mind, I decided to restrain from using everything but rendering, inspector and assets database. All functions that my physics engine should have, such as collision detection and physics simulation, I am going to implement myself.

## Part 1: Collision detection via GJK algorithm

### Choosing the algorithm

First function that I needed to implement is, of course, **collision detection**. With the goal in mind, I did research and found out about a lot of different collision detection algorithms, many of which, however, had one crucial flaw that I needed to get rid of in order to create physics engine: they implemented collisions between certain types of primitives, such as spheres or cubes. I wanted for my engine to work with almost any kind of mesh. After a bit of time, I found out about **GJK (Gilbert–Johnson–Keerthi) algorithm**.

GJK algorithm works with any kinds of convex shapes, which was exactly what I wanted. It is also fast, so it is possible for me to make it work in runtime.

There is also an extended version, which provides the distance between two closest points of objects, but I decided against implementing it because simple physics engine that I wanted to create has no need for that distance.

### Underlying principles

GJK is a rather interesting and elegant algorithm. To be honest, implementing it was a very interesting experience for me.

#### Minkowski Difference

GJK works around **Minkowski difference**. Minkowski difference is pretty easy to understand: it is a volume of points, each one of which is a difference between two different points of two shapes.

![[Minkowski Difference.png|700]]
<center><i>Example of Minkowski Difference. Here, red sphere is an origin and white spheres are a part of the Minkowski Difference of two shapes. You can experiment with it in "Minkowski Difference Demo" scene.</i></center>

What is interesting, when two shapes, regardless of their topology, collide, difference between at least two of their points must be a vector (0;0;0) - an *origin*. So, to know whether to shapes collide, all you need to do is to understand whether these shapes' Minkowski difference contains an origin.

#### Support points

It is important to understand that to know whether the Minkowski Difference contains the origin, you do not need whole Minkowski Difference (more than that, it simply impossible to calculate the difference between all points of a 3D shape since this shape contains infinite amount of points). 

What you need is the topology of the surface of the Minkowski Difference. For that, there is no need for the difference of all points, only the difference that will result in the most distant point in certain direction.

This difference (while working with convex shapes) is the result of subtracting the point with the smallest projection on the direction from the point with the biggest projection. Also, the point with the smallest projection on the direction *d* is always the point with the biggest projection on the direction *-d*. 

So, in GJK the point with the biggest projection on a direction is called **Support points**. These support points are what define the shape of the Minkowski Difference.

#### Building a simplex

The last and the most interesting part of GJK is calculating whether the shape defined by support points is containing the origin. To do it, GJK is constantly building a simplex - the simplest shape in certain dimension (triangle in 2D, tetrahedron in 3D) - until one of them either is the closest to the origin but does not contain it (meaning, the shapes are not colliding) or contains the origin (meaning, the shapes are colliding).

Building a simplex is techically consists of four steps:
1. Point
2. Line
3. Triangle
4. Tetrahedron

First step, point, is the easiest one - you have to get a support point in a random direction (though a good guess can speed up algorithm a little) and subtract a support point in the opposite direction. **This operation is an important one, so lets say that a support point of the Minkowski Difference in the direction *d* is a support point of one shape in the direction *d* minus a support point of the other shape in the direction *-d*.**

Second step, line, is also fairly simple. First, you get direction from the point from step one towards the origin, and then get the support point of the Minkowski Difference in this direction. After that, you have to check whether this point is placed after the origin. Doing that is simple, you just need to get the dot product of the second point and the direction. If the dot product is greater than zero, point is on the other side. If it is not, than shapes are not colliding. **This operation is also an important one, so even if I do not say it explicitly, you have to check every point of the simplex this way.**

After compliting the line, you need to get the third point, but to do it, you need a direction. This direction must be towards the origin. Directions from either points will not be enough, since they just will return us points that the line already contains. To calculate this direction, we need to calculate a direction from line itself towards the origin.

It is fairly simple. Lets say, the first point is called A, the second - B, and the origin - O. Then:

$$
normal=cross(O-A,B-A)
$$
$$
direction = cross(normal,B-A)
$$
Also, you need to check whether direction is pointing towards the origin. To do that, calculate dot product of any point on the line and the direction, and if it is positive, you have to inverse the direction.

After getting this direction, you have to get the support point of the Minkowski Difference and add it to the simplex. After that, you have to check whether the origin lies within the triangle. To do that, calculate normal as in the second step, but instead of using the origin, use the opposite point *(for triangle ABC, C is the opposite point for the line AB)* and inverse it. Resulting direction will be the normal vector, pointing outwards from the triangle. Then, you check whether a dot product
between this normal and the origin minus any of the points that the line contains is positive. After that, you check the same for the other sides of the triangle. If any is positive, the origin is outside of the triangle. In this case, you delete the opposite point from the triangle and return to the second step (the simplex is now a line). If all the dots are negative, the origin is somewhere within the triangle. You get a normal vector from the triangle's plane towards the origin, get a new support point of the Minkowski Difference, and add it to the simplex. Resulting simplex will be a tetrahedron.

After getting the tetrahedron, you need to calculate normals for each face and check whether the origin is inside of the tetrahedron (a dot product of the normal and one of the points on the face is positive and a dot product of the normal and the opposite point of the tetrahedron is negative).

If all checks are true, we successfuly found the tetrahedron that contains the origin, meaning the shapes are colliding.

If one of the checks are false (there is always only one), we need to determine for which face the check is false and delete the opposite point to it. After that, we return to the third step.

Be sure to check each of the points as I mentioned in the step two and if the simplex does not already contain a new point. If any of these checks are false, than the shapes are not colliding.

![[GJK Demo.png]]
<center><i>It is a demo for the GJK algorithm. You can inspect it in the "GJK Demo" scene.</i></center>

You can choose any of the existing objects in the demo scene. You also can duplicate any of them and change their settings. For objects that marked as Mesh, you can change mesh for whichever convex mesh you want in a Mesh Filter component.