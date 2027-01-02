# Unity Collision Detection

## Introduction

Greetings, everyone who reads this. My name is Artem, and I am creating this project as an example of my ability to understand and implement complex algorithms. Consider this as an addition to my portfolio.

What I am trying to implement is something I was interested in for a long time: my own collision detection. Surely, there is already implemented version of collision detection in Unity, but I have always wondered how it works behind the scene.

Before beginning, I also must decide what tools among Unity toolkit I can use. With the goal of understanding underlying principles of collision detection in mind, I decided to restrain from using everything but rendering, inspector and assets database. All functions that my collision detection should have, such as understanding whether two objects are colliding and if they do, where and how they are colliding.

## Part 1: Knowing whether two objects are colliding with the GJK algorithm

First function that I needed to implement is, of course, collision detection in general. I needed to teach a computer to determine whether an object collide with other objects. With the goal in mind, I did research and found out about a lot of different collision detection algorithms, many of which, however, had one crucial flaw that I needed to get rid of: they implemented collisions between certain types of primitives, such as spheres or cubes. I wanted for my detection algorithm to work with almost any kind of mesh. After a bit of time, I found out about the **GJK (Gilbert–Johnson–Keerthi) algorithm**.

The GJK algorithm works with any kinds of convex shapes, which was exactly what I wanted. It is also fast, so it is possible for me to make it work in runtime. The GJK is a rather interesting and elegant algorithm. To be honest, implementing it was a very interesting experience for me.

### Minkowski Difference

The GJK works around **Minkowski difference**. Minkowski difference is pretty easy to understand: it is a volume of points, each one of which is a difference between two different points of two shapes.

![Minkowski Difference example](https://github.com/Verrner/Unity-Collision-Detection/blob/main/README%20Resources/Minkowski%20Difference.png)

In the picture you can see an example of Minkowski Difference. Here, red sphere is an origin and white spheres are a part of the Minkowski Difference of two shapes. You can experiment with it in "Minkowski Difference Demo" scene.

What is interesting, when two shapes, regardless of their topology, collide, difference between at least two of their points must be a vector (0;0;0) - an *origin*. So, to know whether to shapes collide, all you need to do is to understand whether these shapes' Minkowski difference contains an origin.

### Support points

It is important to understand that to know whether the Minkowski Difference contains the origin, you do not need whole Minkowski Difference (more than that, it simply impossible to calculate the difference between all points of a 3D shape since this shape contains infinite amount of points). 

What you need is the topology of the surface of the Minkowski Difference. For that, there is no need for the difference of all points, only the difference that will result in the most distant point in certain direction.

This difference (while working with convex shapes) is the result of subtracting the point with the smallest projection on the direction from the point with the biggest projection. Also, the point with the smallest projection on the direction `d` is always the point with the biggest projection on the direction `-d`. 

So, in the GJK the point with the biggest projection on a direction is called **Support points**. These support points are what define the shape of the Minkowski Difference.

### Building a simplex

The last and the most interesting part of the GJK is calculating whether the shape defined by support points is containing the origin. To do it, the GJK is constantly building a simplex - the simplest shape in certain dimension (triangle in 2D, tetrahedron in 3D) - until one of them either is the closest to the origin but does not contain it (meaning, the shapes are not colliding) or contains the origin (meaning, the shapes are colliding).

Building a simplex is techically consists of four steps:
1. Point
2. Line
3. Triangle
4. Tetrahedron

First step, point, is the easiest one - you have to get a support point in a random direction (though a good guess can speed up algorithm a little) and subtract a support point in the opposite direction. **This operation is an important one, so lets say that a support point of the Minkowski Difference in the direction `d` is a support point of one shape in the direction `d` minus a support point of the other shape in the direction `-d`.**

Second step, line, is also fairly simple. First, you get direction from the point from step one towards the origin, and then get the support point of the Minkowski Difference in this direction. After that, you have to check whether this point is placed after the origin. Doing that is simple, you just need to get the dot product of the second point and the direction. If the dot product is greater than zero, point is on the other side. If it is not, than shapes are not colliding. **This operation is also an important one, so even if I do not say it explicitly, you have to check every point of the simplex this way.**

After compliting the line, you need to get the third point, but to do it, you need a direction. This direction must be towards the origin. Directions from either points will not be enough, since they just will return us points that the line already contains. To calculate this direction, we need to calculate a direction from line itself towards the origin.

It is fairly simple. Lets say, the first point is called A, the second - B, and the origin - O. Then:

```
normal=cross(O-A,B-A)
direction = cross(normal,B-A)
```

Also, you need to check whether direction is pointing towards the origin. To do that, calculate dot product of any point on the line and the direction, and if it is positive, you have to inverse the direction.

After getting this direction, you have to get the support point of the Minkowski Difference and add it to the simplex. After that, you have to check whether the origin lies within the triangle. To do that, calculate normal as in the second step, but instead of using the origin, use the opposite point *(for triangle ABC, C is the opposite point for the line AB)* and inverse it. Resulting direction will be the normal vector, pointing outwards from the triangle. Then, you check whether a dot product
between this normal and the origin minus any of the points that the line contains is positive. After that, you check the same for the other sides of the triangle. If any is positive, the origin is outside of the triangle. In this case, you delete the opposite point from the triangle and return to the second step (the simplex is now a line). If all the dots are negative, the origin is somewhere within the triangle. You get a normal vector from the triangle's plane towards the origin, get a new support point of the Minkowski Difference, and add it to the simplex. Resulting simplex will be a tetrahedron.

After getting the tetrahedron, you need to calculate normals for each face and check whether the origin is inside of the tetrahedron (a dot product of the normal and one of the points on the face is positive and a dot product of the normal and the opposite point of the tetrahedron is negative).

If all checks are true, we successfuly found the tetrahedron that contains the origin, meaning the shapes are colliding.

If one of the checks are false (there is always only one), we need to determine for which face the check is false and delete the opposite point to it. After that, we return to the third step.

Be sure to check each of the points as I mentioned in the step two and if the simplex does not already contain a new point. If any of these checks are false, than the shapes are not colliding.

![The GJK Demo](https://github.com/Verrner/Unity-Collision-Detection/blob/main/README%20Resources/GJK%20Demo.png)

In this picture you can see a demo for the GJK algorithm. You can inspect it in the "GJK Demo" scene. You can choose any of the existing objects in the demo scene. You also can duplicate any of them and change their settings. For objects that marked as Mesh, you can change mesh for whichever convex mesh you want in a Mesh Filter component.

## Part 2. Normal and depth via EPA

The GJK algorithm allows to know whether two objects collide, but it is not enough. For the collision detection algorithm I had in mind, I needed to know where objects collided, how deep they intersected with each other and a direction of this collision. To do that, I needed a second algorithm that works greatly with the GJK - **EPA (Extending Polytope Algorithm)**.

The idea of the algorithm is fairly simple, but, to be honest, I had a hard time making it work. It involves a lot of work with topology. There is no room for any mistake, so implementing it was the hardest part so far.

### Polytope

Now, underlying principle of the EPA is simple: you build a convex shape (polytope) and expend it. Firstly, we already got a simplex that contains the origin from the GJK. Then we need to convert every face of the simplex into a special EPA face that contains normal of this face and a distance between the plane of the face and the origin.

The polytope itself has to extend until extending it furher will not bring any meaningful shanges or until further extending is impossible. A goal of this extending is simple: we need the polytope to contain the face of the surface of the Minkowski Difference that is closest to the origin. This face is the face where collision happened, and by projecting the origin on this face, we can determine the point of the collision. Normal of this face will be the normal of the collision, and a distance from the face to the origin is the depth of the collision.

The idea behind the extension of the polytope is also rather simple: you have to get the normal of the face of the polytope with the least distance from the origin. A support point of the Minkowski Difference along this normal is the new point of the polytope. However, getting this point is simple. What is not simple is how to rebuild the polytope so that it contains the new point and also is convex. For that, there is also an important technique in the EPA - **horizon edges**.

### Horizon edges

Horizon edges are edges that outline the faces that need to be deleted from the polytope for it to remain convex after addition of a new point. To determine whether a face needs to be deleted, you have to check whether a dot product of the normal of the face and the new point is positive. To determine which of edges of the polytope are horizon, you need to loop for every single face and check whether the face needs to be deleted. If it does, check whether the edges of the face are already in the list of the horizon edges, and if they are, delete them from the list. If they are not, add them. After these manipulations with the list are done, delete the face from the polytope.

Horizon edges will be the resulting list after all these checks. **It is also extremely important to not mess up with orientation of the edges.**

After calculating the horizon, connect each one horizon edge to the new point. Resulting triangles will be new faces.

### Determining when to stop

After selecting a new point, but before adding it to the polytope, check whether the distance between the closest face and the origin subtracted from a dot product of this point and the normal of the closest face is greater than a precision of the EPA. This precision you need to determine yourself. The less it is, the more accurate the results of the EPA will be. Price for the accuracy is speed of the EPA, though.

If the distance subtracted from the dot is less than the precision, count the EPA done.

### Results

The distance and the normal of the closest face are close to actual result, but there are still a little of math left to do with them. First, if faces are lying almost in the same plane, distances between these faces and the origin are almost equal. If there are faces like these in the result, resulting distance will be correct, but the normal will not. To fix that, loop through every face with the distance almost the same with the closest face and for the each face calculate barycentric coordinates of the projection of the origin on the face.

The face with all barycentric coordinates positive and the distance closest to the distance of the closest face is the true resulting face.

You can get the normal and the depth of the collision from that face. With barycentric coordinates calculated, you can also calculate the approximate resulting point. This point will be correct when two edges or vertices are colliding, but it will not be good enough when an edge and a face or two faces colliding. To calculate the actual resulting point of the collision, you need to clip colliding faces.

### Demo

![EPA Demo](https://github.com/Verrner/Unity-Collision-Detection/blob/main/README%20Resources/EPA%20Demo.png)

In this picture you can see a demo for the EPA. It works similarly to the GJK demo. You can find the EPA demo in the "EPA Demo" scene.

## Part 3. Determining actual points of the collision via Clipping

First, it is obvious that if an edge and a face or two faces are colliding, you will get more than one point of collision. There is no problem, though, because it is easy to clip colliding faces and determine collision points.

To do that, you need to get actual colliding faces. It is easy to determine which faces are colliding, knowing the normal of the collision. There must be one face for each of the colliding objects. The face with a normal closest to the normal of the collision is a reference face.

Than determine vertices of the clipped shape by projecting edges of the other face on the reference face and checking whether points of projections are inside of the reference face. If all are, add all of them into resulting points. If all are not, do nothing. If one of them are, but the other are not, add the first one into resulting points and then calculate an interpolation between these two points by distance from the closest edge of the reference face and add this interpolation into resulting points.

After that, return these resulting points as collision points.

## Conclusion

To conclude, in the span of few weeks I managed to implement a collision detection system from scratch. It was interesting to understand principles behind such a low level technique and hard to implement it by myself, but in the end, I learned a lot of things not only about collisions, but about vectors and topology.

You can inspect the result of my work by downloading and importing the [Unity Package](https://github.com/Verrner/Unity-Collision-Detection/blob/main/Package.unitypackage). There are all of my scripts and demo scenes.

![Collision Demo](https://github.com/Verrner/Unity-Collision-Detection/blob/main/README%20Resources/Collision%20Demo.png)

There is also a demo scene for inspecting collisions - **"Collisions Demo"** scene. Both gizmos and the inspector works only for the selected object, though, so I recommend pinning the inspector tab with the manager object selected, and then move and interact with any object in the scene.

Thank you for your time.
