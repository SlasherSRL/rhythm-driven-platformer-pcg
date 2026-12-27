# Rhythm defined difficulty procedural generation



A procedural level generation algorithm for 2D platformers that uses rhythmic pacing to dynamically control difficulty and level flow. Developed as a university course project at Luleå University of Technology (LTU) in early 2026.



## About the Project

Traditional procedural generation often struggles to balance variety with fair, intentional pacing. This project addresses that challenge by representing rhythm as a sequence of difficulty budgets that dictate the flow of gameplay challenges across a 2D platformer level.

Rather than relying on pure randomness, the generator populates fixed-size level chunks using weighted platforming templates, ensuring consistent difficulty progression and varied terrain configurations while guaranteeing every level remains playable.



**Included in this repository:**

* **Playable Build:** Test the generator and play through generated levels firsthand (builds can be found in build folder).

* **Project Report (2026):** Full documentation covering the algorithm's design, testing, and evaluation (`[ProceduralGenerationReport.pdf]`).



## How It Works

* **Rhythm-Driven Difficulty Budgets:** Rhythm is modeled as a sequence of numerical budgets that control challenge intensity and pacing over time.

* **Chunk & Template Generation:** Levels are divided into fixed-size chunks populated with predefined action templates (such as gaps, ramps, and height changes), each assigned a difficulty cost that cannot exceed the chunk's budget.

* **Global Playability Pass:** Before terrain tiles are placed, a global validation pass connects adjacent chunks and enforces playability constraints so no impossible jumps occur.



## Tech Stack

* **Engine / Framework:** Godot

* **Language:** C#





## Getting Started



### Running the Build

1. Navigate to the `[procedural-gen/Build]` folder

2. Run `[ProceduralGenNoDebug.exe]`. This project was built and tested with Windows



### Controls

* **Move:** `A` / `D` 

* **Jump:** `Space`



To regenerate levels restart the application.



## Key Takeaways from the Report

* **Consistent Progression:** Representing rhythm as sequential difficulty budgets successfully produces repeatable pacing curves without sacrificing layout variety.

* **Guaranteed Playability:** Combining cost-constrained action templates with a global connectivity pass reliably generates complete, beatable 2D platformer levels.



## Credits & Assets

* **2D Sprites & Tiles** [New Platformer Pack](https://kenney.nl/assets/new-platformer-pack) by [Kenney](https://kenney.nl) (CC0 1.0 Universal).

## License
The source code is distributed under the [MIT License](LICENSE). The included 2026 project report is provided for reading and educational reference only.


