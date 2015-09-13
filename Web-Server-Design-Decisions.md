What the web server will do:

* User account creation/management
* Submitting game replays to calculate score
* Browsing scores and replays others have submitted
* Participate in events (if time)
* Admin portal (if time)

##Alex's thoughts:

If we go for server sided templating, the only real API endpoint we need is the score submission - we can use oauth to authenticate so user account data isn't stored in the application.

I'm partial to Python/Flask/Jinja2 for this since it's so simple, but if others would rather use Node/Express/Jade or some other language/framework/templating engine, that's fine too. 

WE ARE NOT USING MONGODB OR ANY OTHER NOSQL DATABASE! THIS IS VERY CLOSE TO NON-NEGOTIABLE! If you really want to use a NoSQL database, come up with how it provides better service AND security for our specific application compared to PostgreSQL or MariaDB. 

The hardest part about this server is going to be implementing a game replay engine on the server side to verify scores. 