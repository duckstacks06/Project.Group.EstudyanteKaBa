# Estudyante Ka Ba?

**Estudyante Ka Ba?** is a document-inspection and anomaly-detection desktop game built in C# using Windows Forms (.NET) and NAudio. Playing as a campus security guard, you inspect the students of CVSU's physical ID cards against the official school registry ledger, spot visual, audible, and record anomalies, and decide whether to approve or deny entry before reaching 3 mistakes.

- **Repository:** [https://github.com/duckstacks06/Project.Group.EstudyanteKaBa.git](https://github.com/duckstacks06/Project.Group.EstudyanteKaBa.git)
- **Built With:** C# / Windows Forms (Visual Studio 2022 Community) & NAudio

---

## Group Members

| Name | Role |
| :--- | :--- |
| **Roa, Yaheez** | Lead Developer / Music Producer |
| **Manjares, Joaquin** | Resources Manager / Debugger |
| **Segismundo, Matthew** | Asset Artist |
| **Sagayno, Jorel** | Assistant Resource Manager |
| **Chan, Marion** | Programming Assistant |

---

## How to Play / Game Mechanics

1. **Inspect the Visitor:** Each round, a student approaches the security desk with a portrait, voice line, physical Student ID Card, and an official System Record in the ledger.
2. **Compare Documents:** Hover over the **ID Card** icon and the **Ledger** icon (`gameForm`) to inspect and cross-check:
   - **Name & Portrait**
   - **Age** (Physical appearance/card vs. System Record)
   - **Student ID Number** (checking for swapped numbers, missing/extra digits, or altered characters)
   - **Course / Major** (`BSCS`, `BSIT`, `BSA`, `BSEE`)
   - **Card Expiry Year** (must not be expired)
3. **Make Your Decision:**
   - Click **Approve** (Check icon) if all details are valid and match the system record.
   - Click **Deny** (Wrong icon) if you spot an anomaly or discrepancy.
4. **Score & Mistakes:** Every accurate call increases your **Score**, while every wrong decision adds a **Mistake**. Reaching **3 Mistakes** triggers a security breach and ends the run (`endingForm`).

---

## Summary of Features Implemented

- **Dynamic Visitor & Anomaly Generation:** Procedurally pairs student names, ages, courses, and generated ID numbers with either legitimate student profiles or randomized anomaly variants (`VisitorFactory`, `StudentFactory`, `AnomalyFactory`, `GameData`).
- **Four Distinct Anomaly Types:**
  - **ID Mismatch (`IdMismatchAnomaly`):** Completely different ID number or subtle character/digit tampering.
  - **Wrong Major (`WrongMajorAnomaly`):** Course on the physical ID does not match the official student record.
  - **Expired Card (`ExpiredCardAnomaly`):** Card expiration year is earlier than the current year.
  - **Age Mismatch (`AgeMismatchAnomaly`):** Visitor's presented age conflicts with their registered age.
- **Interactive Desk UI & Hover Inspection:** Custom hover panels (`pnlCardStage`, `pnlLedgerStage`) allow smooth inspection of the student's ID and ledger without accidental UI flickering (`gameForm`).
- **Original Soundtrack & Custom Audio System:** Features original music produced by Yaheez Roa, seamless background looping (`LoopStream`, `AudioManager`), custom sound effects (`sfx_click`, `sfx_correct`, `sfx_wrong`), and randomized normal/anomalous character voice lines (`AssetManager`).

---

## Implementation of the Four OOP Pillars

Our codebase applies the four core principles of Object-Oriented Programming across the `Models`, `Factories`, `Services`, and `Forms` namespaces:

### 1. Abstraction
- **`Person` (`Models/Person.cs`) & `Anomaly` (`Models/Anomaly.cs`):** `Person` defines the high-level blueprint for every visitor arriving at the gate (holding shared attributes like `Name`, `Age`, and `PhysicalCard` alongside abstract/virtual behaviors such as `VerifyDocuments()` and `DescribeVerdict()`). `Anomaly` abstracts the shared structure of invalid visitors so `GameManager` and `gameForm` can interact with any visitor without needing to know low-level validation details.

### 2. Encapsulation
- **`GameManager` (`Services/GameManager.cs`):** Protects core game state (`CurrentVisitor`, `CurrentRecord`, `Score`, `Mistakes`) using `public static ... { get; private set; }` properties. UI forms like `gameForm` can read the score or current visitor, but only `GameManager` methods (`Reset()`, `ProgressToNextVisitor()`, `Decide()`) can modify game state.
- **`StudentIdCard` (`Models/StudentIdCard.cs`) & `StudentRecord` (`Models/StudentRecord.cs`):** Bundle related document fields (`IdNumber`, `Major`, `ExpiryYear`, `Age`) into cohesive, self-contained data objects.
- **`AssetManager` (`Services/AssetManager.cs`) & `AudioManager` (`Services/AudioManager.cs`):** Encapsulate resource caching (`_images` dictionary) and audio playback streams behind clean methods (`GetPortrait()`, `GetVoice()`, `PlaySfx()`, `PlayMusic()`).

### 3. Inheritance
- **`Student` (`Models/Student.cs`) & `Anomaly` (`Models/Anomaly.cs`) inherit from `Person`:** Both valid students and anomalous visitors reuse common properties (`Name`, `Age`, `PhysicalCard`) from the base `Person` class.
- **Specific Anomaly Subclasses inherit from `Anomaly`:** `IdMismatchAnomaly`, `WrongMajorAnomaly`, `ExpiredCardAnomaly`, and `AgeMismatchAnomaly` all extend `Anomaly`, inheriting its base behavior while specializing their own failure conditions.

### 4. Polymorphism
- **Runtime Method Overriding (`VerifyDocuments()` & `DescribeVerdict()`):** `GameManager.Decide()` calls `CurrentVisitor.VerifyDocuments()` and `CurrentVisitor.DescribeVerdict()` on a `Person` reference without using `if/else` chains to check the visitor's concrete type. At runtime, `Student` returns `true` (valid entry), while `IdMismatchAnomaly`, `WrongMajorAnomaly`, `ExpiredCardAnomaly`, and `AgeMismatchAnomaly` each execute their own overridden `VerifyDocuments()` and `DescribeVerdict()` implementations to explain the exact flaw caught.
- **Factory Creation Delegates (`AnomalyFactory`):** Uses a polymorphic list of factory functions (`List<Func<string, int, StudentRecord, Anomaly>>`) so `CreateRandomAnomaly()` can instantiate any `Anomaly` subclass uniformly.
