# DECISIONS

Each member writes their own lines: what I asked the AI, what it did wrong, what I changed.

## Aizhan Sagatova (Enemies + AI)
My part is the enemies: the wolf and the fox.
- I asked the AI to make the wolf and the fox. They walk between points. When they see a sheep, they go to it. When the lantern light is near, they run away. After some time they give up.
- The AI made a mistake: the wolf attacked from a long distance (0.9). The flock died in 3 seconds. I changed the attack distance back to 0.7.
- I added extra wolves (WolfWave.cs). They come every few seconds and run straight to the nearest sheep.
- I added the Flash button (LanternFlash.cs). When I press it, all wolves and foxes near me are scared and run away for a few seconds. It costs some oil.
- I read Wolf.cs and I can explain it. The wolf has 3 states: Patrol, Chase, Attack. Light is checked first, so the wolf always runs away from the lantern. The wolf copies its data with Instantiate, so the level speed does not change the asset file.
- I also read Fox.cs and WolfWave.cs and I can explain them. The fox is the same as the wolf but faster, and it steals the sheep at once. WolfWave.cs makes extra wolves: the first after 15 seconds, then one every 18 seconds, and the number of extra wolves is the level number. The extra wolves come from the left or right edge and always go to the nearest sheep.
- I changed the wolf see radius in WolfData from 6 to 5 by myself. Now the wolf sees the sheep later, so the first part of the night is a little easier.
- The AI made the end buttons (Restart, Menu, Next level), but they did not work, because a picture was on top of them. I turned off the touch on that picture and the buttons work now.

## Zhalgas Kairgali (Levels + balance)
I added the fuel consumption rate for the lamp. At each level, the rate increases.
Using AI, I identified errors that sometimes prevented the wolf from attacking the sheep.
I optimized the joystick for the phone screen and the player’s movement.

## Didar Nurboluly (Saves + Settings + Sound + UI + Languages)
(Didar writes his own lines here. His work: PR #12, best sheep count per level, stars, level selection and reset.
I asked AI to help me create a save system, star ratings, level selection and progress tracking.
AI suggested code that caused an error in the win condition, and the result text did not fit on the screen.
I fixed the condition and adjusted the UI text size in Unity.
I improved language saving, added new UI translations and made the background music volume configurable.)

## Parts without an owner yet
Player + controls, Sound + UI + languages, Ads + performance. The code exists (PlayerController, VirtualJoystick, AudioManager, Loc, AdManager with Google test ids, EffectPool). Owners must be named before the defence.
