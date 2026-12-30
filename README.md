# The Birds Still Sing

**A canary goes abroad to study, in the best cage the family could afford.**

[**Play it in your browser**](https://michaelypp.github.io/birds-still-sing/). About fifteen minutes, in English or Chinese, on a computer or a phone, nothing to install. Best with headphones. [Trailer](https://michaelypp.github.io/portfolio/media/birds-still-sing-trailer.mp4) (93 s). [中文说明](README.zh.md)

[![A golden cage in the dark with a canary in it, and the title: The Birds Still Sing](docs/media/cover.jpg)](https://michaelypp.github.io/birds-still-sing/)

The five front bars of the cage are five notes. Press 1–5, or pluck them with the mouse or a finger. That is all there is to learn, and it is how you do everything: sing your mom's tune back to her, hand in your homework, laugh along with jokes you didn't get, send three hundred applications.

Then the lights go out, and the five notes are all you have left to see by. **Sing first. Then you see.**

Only got two minutes? Go straight to [the phone call home](https://michaelypp.github.io/birds-still-sing/#5), [the three hundred applications](https://michaelypp.github.io/birds-still-sing/#6) or [the mine](https://michaelypp.github.io/birds-still-sing/#8).

| | |
| --- | --- |
| ![The class in week fourteen: a canary, a machine glowing turquoise in the next cage, and eggs with screens in every other seat. A+ everywhere](docs/media/class-en.jpg) | ![A party in purple light. Everybody hangs in a cage of their own, and somebody tells a joke with half of its words blacked out](docs/media/party-en.jpg) |
| ![A video call at night. The letters of what you said are falling off, and what is left says: I'm fine](docs/media/call-en.jpg) | ![Paper planes going off in every direction, each with a job on it, over a sea of polite refusals](docs/media/sea-en.jpg) |
| ![The lift goes down past the names of jobs nobody has any more](docs/media/shaft-en.jpg) | ![The mine in the dark. A ring of light runs out from the bird and draws the rock](docs/media/mine-en.jpg) |

## Ten chapters

1. **Nest Egg.** Mom hums a note, you sing it back, and every note becomes one more bar.
2. **Free as a Bird.** Your first flight. Flap as hard as you like: you're in a cage, in a seat, over the sea.
3. **Parrot Fashion.** A line takes you a week to learn. Your new classmate, Parrot 1.0, asks to hear it again, and has it. Parrot 2.0 finishes it before you do. By week fourteen there's a Tab key, and nobody else in the room is breathing.
4. **Birds of a Feather.** They laugh, you press Space. Wait until you've understood the joke, and you are half a beat late.
5. **Good News Only.** Mom calls from tomorrow. Whatever you tell her, the letters fall off until “I'm fine” is left.
6. **Wild Goose Chase.** Three hundred applications, thrown in every direction. The answers come back.
7. **Spread Your Wings.** Graduation. The lift only goes one way.
8. **Canary in a Coal Mine.** Every note runs ahead of you as a ring of light and draws the rock it touches. Somebody down there still knows the line you have forgotten.
9. **Dawn Chorus.** Birds start singing before the dawn, not after.
10. **Under Their Wing.** This one you'd better see for yourself.

| | |
| --- | --- |
| 1 2 3 4 5, or the mouse on the bars | five notes |
| Space, or a click anywhere else | sing your own song, flap, laugh along |
| Arrows, WASD, or hold the mouse | fly |
| Tab | autocomplete |
| R | hear it again |
| F (hold) | speed up, in chapters you have finished |
| Esc | pause, all lines so far, settings |

In the first five chapters the bird can also hum with 1 to 5 while the story is playing. The story goes on as it is, but in every chapter somebody else hears it.

On a phone a finger does all of it: tap the bars to sing, tap anywhere for Space, hold to fly. It is better sideways.

Text size, how long lines stay, hints, sounds shown as numbers, and every key can be set. Nothing can be lost.

## Two versions

**In the browser:** this folder, no build step. `python3 -m http.server`, then open `localhost:8000`.

**In Unity:** [`unity/`](unity) is the same game in C# for Unity 6 (6000.6.9f1, URP). In Unity Hub choose *Add project from disk*, pick that folder and press Play. Its menu *鸟儿还在唱* starts any chapter, checks the texts and builds for Windows or the web. [Where to change what](unity/Assets/BirdsStillSing/README.md) (in Chinese).

Every sentence in both languages, every melody and every number that sets the difficulty is in one file, [`content.json`](unity/Assets/BirdsStillSing/Data/content.json). Both versions read the same one.

```sh
python3 -m http.server             # play it at localhost:8000
python3 tools/web.py               # words changed in the Unity project? This brings them into the browser version
python3 tools/web.py --shapes      # the same for birds and places, after models.py or sets.py
node tools/play.mjs                # a test player goes through all ten chapters, in both languages
node tools/play.mjs --touch        # the same on a phone, with nothing but a finger
node tools/play.mjs --random 10    # ten players who press anything
node tools/film/film.mjs           # the game films its own trailer
```

The last four need Chrome and `npm i puppeteer-core`, and the trailer also needs ffmpeg.

## How it is made

| Part | How |
| --- | --- |
| Story | A chapter is one routine that is read from top to bottom like a script: say this, wait, let them sing, fall apart ([`ch5_call.js`](js/ch5_call.js), [`Ch5Call.cs`](unity/Assets/BirdsStillSing/Scripts/Chapters/Ch5Call.cs)) |
| Light | A sung note is a real light in the scene: a ring that grows, colours what it passes and draws the lines of the rock. In the mine it is the only one ([`engine.js`](js/engine.js), [`Rock.shader`](unity/Assets/BirdsStillSing/Data/Shaders/Rock.shader)) |
| Sound | Everything is synthesised in Python on the same five notes, so whatever you sing fits what is playing ([`sounds.py`](unity/Assets/BirdsStillSing/Tools~/sounds.py)). Crowds are birds too: the chorus in the classroom is nine of them on one note, and the laughter at the party is a lot of falling chirps. |
| Models | The birds are sculpted in Python as signed distance fields ([`models.py`](unity/Assets/BirdsStillSing/Tools~/models.py)). The places are built in Python too, one function each: the balcony at home, the plane, the lecture hall, the sea of paper, the mine ([`sets.py`](unity/Assets/BirdsStillSing/Tools~/sets.py)). Every part knows what it is made of, wood, enamel, cloth or stone, and the shade in its corners is worked out in advance; one shader does the rest ([`Set.shader`](unity/Assets/BirdsStillSing/Data/Shaders/Set.shader)). |
| Your song | On the phone you sing something for your mom, anything you like. The game keeps it. In the dark it's what wakes the others, and when you come home it's what she hums. |
| Browser | three.js for the plumbing, shaders of its own on top. When frames get slow, it draws fewer points instead of getting slower. |
| Trailer | The game plays its own scenes one picture at a time and writes down every sound. The music is played by the same instruments, from the same kind of notes ([`tools/film`](tools/film)) |

## Credits and licence

A game by Michaelyp.

Code, models, sounds and music are under the [MIT licence](LICENSE). The fonts, LXGW WenKai, Noto Serif SC and Noto Sans SC, are under the [SIL Open Font License](assets/licenses), and three.js is MIT.
