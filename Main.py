class player1:
    name = "Zach"
    health = 10

    def takeDamge(self):
        self.health -= 3

class player2:
    name = "Man"
    health = 10

    def takeDamage(self):
        health -= 3

p1 = player1()
p2 = player2()

p1.takeDamge()

print(p1.name, "took 3 damage,")
print(p1.name, "health is now ", p1.health)
