# VR-engine-project

### Project Header:

* Jenna Wong (jewong@sfsu.edu)
* Shah Rukh Humayoun (humayoun@sfsu.edu)

### Project members:
* Gautami Gudla (gkollolusrinivasa@sfsu.edu)
* Astha Kumar
* Preetham Ramesh

#### Previous members:
* Prathiba Ramesh (pramesh@sfsu.edu)
* Purva Zinjarde (pzinjarde@sfsu.edu)
* Khanh Nguyen (knguyen61@sfsu.edu)
* Steffi Win (pwin@mail.sfsu.edu)
* Thomas Yu (yyu10@mail.sfsu.edu)
* Yongjian Pan (ypan5@mail.sfsu.edu)

## Project Overview

The mission of the San Francisco State University (SFSU) Virtual Reality Engineering (VR Engine) Program is to use virtual reality (VR) technology to increase safety and improve resilient design in the structural engineering field, as well as educate the broader community about STEM. Fulfilling this mission requires achieving the following objectives:

1. Developing effective engineering curriculum integrating VR to overcome the abstract nature of structural design and theory, better preparing our future engineers for industry.
2. Preparing student and practicing engineers for their participation in post-hazard event reconnaissance, evaluation,and rebuild.
3. Enhancing the training of engineers and construction workers in construction site safety.
4. Improving client-consultant communication throughout project design and construction.
5. Evaluating constructability and practicality of design.
6. Teaching the broader community about engineering and providing scenarios to reinforce safe emergency practices as well as promote STEM.

Collaborating with SFSU’s Department of Computer Science, industry, and field experts, this program will launch a long-term effort to build modules and exercises that will educate and train engineers and serve as a vehicle for communicating with the broader community about engineering and work-based experiences. The target audience for VR Engine’s work will be undergraduate/graduate students and practicing engineers with opportunities to expand to a larger user base outside engineering. With the support and guidance of experts in industry, the program will identify key challenges impacting the current practicing community and develop strategies to improve the preparation of the next generations of engineers. VR Engine believes that education does not end with a college diploma but continues throughout an engineer’s life. This program will harness that inherent curiosity for new knowledge and create new approaches to engage learners at all stages of their careers.

VR Engine will develop VR exercises; test hardware and modules; conduct pilot studies; distribute VR exercises; and review participant data for continued improvement of engineering education, professional trainings, and safety protocols. This data will contribute not only to the assessment of the VR content but provide a basis for evolving and creating new information related to engineering education, training efficacy, safety protocols, and more. VR Engine’s first efforts will focus on undergraduate/graduate civil engineering curriculum, safety assessment evaluator training, construction safety, and the foundations for an engineering VR Library.

---

## Current Goals
1. Keep developing the avatar feature to simulate normal person perspective.
2. Developing project into VR system.

---

## Setup Environment Variables
In order to send the assessment data to Google Forms/Sheets, we need to set up the necessary variables. Please contact one of the members for more details.

1. Create a `.env` file in the root directory of this project. For example:

    `VR-Engine-SFSU/.env`

2. Edit `.env` file to include these variables:
```
GOOGLE_URL=<GOOGLE_FORM_URL_HERE>
FIELD_INSPECTOR_ID=<FIELD_HERE>
FIELD_BUILDING_DESCRIPTION__CONSTRUCTION_TYPE=<FIELD_HERE>
FIELD_BUILDING_DESCRIPTION__OTHER_CONSTRUCTION_TYPE=<FIELD_HERE>
FIELD_BUILDING_DESCRIPTION__OCCUPANCY_TYPE=<FIELD_HERE>
FIELD_BUILDING_DESCRIPTION__OTHER_OCCUPANCY_TYPE=<FIELD_HERE>
FIELD_EVALUATION__CONDITIONS__COLLAPSE=<FIELD_HERE>
FIELD_EVALUATION__CONDITIONS__LEANING=<FIELD_HERE>
FIELD_EVALUATION__CONDITIONS__RACKING=<FIELD_HERE>
FIELD_EVALUATION__CONDITIONS__FALLING=<FIELD_HERE>
FIELD_EVALUATION__CONDITIONS__SLOPE=<FIELD_HERE>
FIELD_EVALUATION__CONDITIONS__OTHER=<FIELD_HERE>
FIELD_EVALUATION__CONDITIONS__OTHER_TYPE=<FIELD_HERE>
FIELD_EVALUATION__ESTIMATED_DAMAGE=<FIELD_HERE>
FIELD_EVALUATION__COMMENTS=<FIELD_HERE>
FIELD_POSTING__POSTING=<FIELD_HERE>
FIELD_POSTING__PLACARD=<FIELD_HERE>
FIELD_ACTIONS__BARRICADES=<FIELD_HERE>
FIELD_ACTIONS__DETAILED=<FIELD_HERE>
FIELD_ACTIONS__OTHER_DETAILED=<FIELD_HERE>
FIELD_ACTIONS__OTHER=<FIELD_HERE>
FIELD_ACTIONS__COMMENTS=<FIELD_HERE>
GOOGLE_STUDY_URL=<GOOGLE_STUDY_URL_HERE>
FIELD_EVALUATION_ID=<FIELD_HERE>
FIELD_EXPLORE__NUM_WINDOWS=<FIELD_HERE>
FIELD_EXPLORE__NUM_WINDOWS_START=<FIELD_HERE>
FIELD_EXPLORE__NUM_WINDOWS_END=<FIELD_HERE>
FIELD_EXPLORE__TIME_TAKEN_WINDOWS=<FIELD_HERE>
FIELD_EXPLORE__NUM_BALCONIES=<FIELD_HERE>
FIELD_EXPLORE__NUM_BALCONIES_START=<FIELD_HERE>
FIELD_EXPLORE__NUM_BALCONIES_END=<FIELD_HERE>
FIELD_EXPLORE__TIME_TAKEN_BALCONIES=<FIELD_HERE>
FIELD_EXPLORE__NUM_STAIRWAYS=<FIELD_HERE>
FIELD_EXPLORE__NUM_STAIRWAYS_START=<FIELD_HERE>
FIELD_EXPLORE__NUM_STAIRWAYS_END=<FIELD_HERE>
FIELD_EXPLORE__TIME_TAKEN_STAIRWAYS=<FIELD_HERE>
FIELD_EXPLORE__NUM_PARKING_ENTRANCES=<FIELD_HERE>
FIELD_EXPLORE__NUM_PARKING_ENTRANCES_START=<FIELD_HERE>
FIELD_EXPLORE__NUM_PARKING_ENTRANCES_END=<FIELD_HERE>
FIELD_EXPLORE__TIME_TAKEN_PARKING=<FIELD_HERE>
FIELD_EXPLORE__NUM_ENTRY_WAYS=<FIELD_HERE>
FIELD_EXPLORE__NUM_ENTRY_WAYS_START=<FIELD_HERE>
FIELD_EXPLORE__NUM_ENTRY_WAYS_END=<FIELD_HERE>
FIELD_EXPLORE__TIME_TAKEN_ENTRYWAYS=<FIELD_HERE>
FIELD_EXPLORE__ALL_DAMAGES_NAME=<FIELD_HERE>
FIELD_EXPLORE__ALL_DAMAGES_NAME_START=<FIELD_HERE>
FIELD_EXPLORE__ALL_DAMAGES_NAME_END=<FIELD_HERE>
FIELD_EXPLORE__TIME_TAKEN_ALLDAMAGE=<FIELD_HERE>
FIELD_DOMAIN__LOCATION_LARGEST_C3=<FIELD_HERE>
FIELD_DOMAIN__LOCATION_LARGEST_C3_START=<FIELD_HERE>
FIELD_DOMAIN__LOCATION_LARGEST_C3_END=<FIELD_HERE>
FIELD_EXPLORE__TIME_TAKEN_LARGESTC3=<FIELD_HERE>
FIELD_DOMAIN__ALL_CRACKS_NAME=<FIELD_HERE>
FIELD_DOMAIN__ALL_CRACKS_NAME_START=<FIELD_HERE>
FIELD_DOMAIN__ALL_CRACKS_NAME_END=<FIELD_HERE>
FIELD_EXPLORE__TIME_TAKEN_ALLCRACKS=<FIELD_HERE>
FIELD_DOMAIN__NUM_DAMAGES__FACADE_FRONT=<FIELD_HERE>
FIELD_DOMAIN__NUM_DAMAGES__FACADE_BACK=<FIELD_HERE>
FIELD_DOMAIN__NUM_DAMAGES__FACADE_LEFT=<FIELD_HERE>
FIELD_DOMAIN__NUM_DAMAGES__FACADE_RIGHT=<FIELD_HERE>
FIELD_DOMAIN__NUM_DAMAGES__FACADE_ALL_START=<FIELD_HERE>
FIELD_DOMAIN__NUM_DAMAGES__FACADE_ALL_END=<FIELD_HERE>
FIELD_EXPLORE__TIME_TAKEN_FACADE=<FIELD_HERE>
FIELD_DOMAIN__NUM_DAMAGES__HORIZONTAL_FRONT=<FIELD_HERE>
FIELD_DOMAIN__NUM_DAMAGES__HORIZONTAL_BACK=<FIELD_HERE>
FIELD_DOMAIN__NUM_DAMAGES__HORIZONTAL_LEFT=<FIELD_HERE>
FIELD_DOMAIN__NUM_DAMAGES__HORIZONTAL_RIGHT=<FIELD_HERE>
FIELD_DOMAIN__NUM_DAMAGES__HORIZONTAL_ALL_START=<FIELD_HERE>
FIELD_DOMAIN__NUM_DAMAGES__HORIZONTAL_ALL_END=<FIELD_HERE>
FIELD_EXPLORE__TIME_TAKEN_HORIZONTAL=<FIELD_HERE>
FIELD_DOMAIN__NUM_DAMAGES__DIAGONAL_FRONT=<FIELD_HERE>
FIELD_DOMAIN__NUM_DAMAGES__DIAGONAL_BACK=<FIELD_HERE>
FIELD_DOMAIN__NUM_DAMAGES__DIAGONAL_LEFT=<FIELD_HERE>
FIELD_DOMAIN__NUM_DAMAGES__DIAGONAL_RIGHT=<FIELD_HERE>
FIELD_DOMAIN__NUM_DAMAGES__DIAGONAL_ALL_START=<FIELD_HERE>
FIELD_DOMAIN__NUM_DAMAGES__DIAGONAL_ALL_END=<FIELD_HERE>
FIELD_EXPLORE__TIME_TAKEN_DIAGONAL=<FIELD_HERE>
FIELD_DOMAIN__NUM_DAMAGES__GLASS_FRONT=<FIELD_HERE>
FIELD_DOMAIN__NUM_DAMAGES__GLASS_BACK=<FIELD_HERE>
FIELD_DOMAIN__NUM_DAMAGES__GLASS_LEFT=<FIELD_HERE>
FIELD_DOMAIN__NUM_DAMAGES__GLASS_RIGHT=<FIELD_HERE>
FIELD_DOMAIN__NUM_DAMAGES__GLASS_ALL_START=<FIELD_HERE>
FIELD_DOMAIN__NUM_DAMAGES__GLASS_ALL_END=<FIELD_HERE>
FIELD_EXPLORE__TIME_TAKEN_GLASS=<FIELD_HERE>
```
