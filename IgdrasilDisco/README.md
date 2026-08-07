# About Disco
Disco - is Igdrasil Engine module based on 
Igdrasil Engine Networking stack that allow to
distribute game engine computations through 
all users in session.

# Main Idea
In game session network only host proceed
computations for game. Clients in other 
side only renders data, that host sends to client.

But that if we give some time-consuming tasks to user?
If we know that we can proof that result of computations, 
sent by user near to truth in time shorter than full computation
we can send computation task to user and on result only
verify that result correct we can reduce host computation time.