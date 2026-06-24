# HMM Probability Calculator

A Windows Forms application implementing the three classical Hidden Markov Model inference algorithms: **Forward**, **Backward**, and **Viterbi**.

**Subject:** Machine Learning — Group 6  
**Authors:** Baraa Lazkani · Humam Yehia  
**Tool:** Microsoft Visual Studio 2010  
**Language:** C# (.NET 2.0/3.5, x86)

---

## Algorithms

| Algorithm | Problem Solved | Direction | Operation | Complexity |
|-----------|---------------|-----------|-----------|------------|
| Forward   | P(O \| λ)     | left → right | Σ (sum) | O(N²T) time, O(NT) space |
| Backward  | P(O \| λ)     | right → left | Σ (sum) | O(N²T) time, O(NT) space |
| Viterbi   | arg max P(Q, O \| λ) | left → right | max | O(N²T) time, O(NT) space |

### Forward Algorithm

Computes the probability of an observation sequence given the model using forward variables α<sub>t</sub>(i):

- **Initialisation:** α₁(i) = πᵢ · bᵢ(o₁)
- **Induction:** α<sub>t+1</sub>(j) = [Σᵢ αₜ(i) aᵢⱼ] · bⱼ(o<sub>t+1</sub>)
- **Termination:** P(O | λ) = Σᵢ α<sub>T</sub>(i)

### Backward Algorithm

Computes the same probability from right to left using backward variables β<sub>t</sub>(i). Serves as a mutual verification — results must match the Forward output.

- **Initialisation:** β<sub>T</sub>(i) = 1
- **Induction:** βₜ(i) = Σⱼ aᵢⱼ bⱼ(o<sub>t+1</sub>) β<sub>t+1</sub>(j)
- **Termination:** P(O | λ) = Σᵢ πᵢ bᵢ(o₁) β₁(i)

### Viterbi Algorithm

Finds the most likely hidden-state path Q* using dynamic programming (max instead of sum), with a back-pointer table ψ for path reconstruction.

- **Initialisation:** δ₁(i) = πᵢ bᵢ(o₁), ψ₁(i) = 0
- **Induction:** δₜ(j) = maxᵢ[δₜ₋₁(i) aᵢⱼ] · bⱼ(oₜ)
- **Back-track:** q*ₜ = ψ<sub>t+1</sub>(q*<sub>t+1</sub>)

---

## GUI Overview

The main window is split into two panels:

**Left — Model Configuration**
- Numeric spinners for N (states) and M (observation symbols)
- *Setup Matrices* button to rebuild input grids
- Editable DataGridView tables for π (initial distribution), A (transition matrix), B (emission matrix)
- Text box for the observation sequence (comma-separated 0-indexed integers, e.g. `0,1,0`)

**Right — Algorithm & Result**
- Combo-box to select Forward / Backward / Viterbi
- Context hint describing the selected algorithm
- *COMPUTE* button (colour-coded per algorithm)
- RichTextBox output panel with monospace, colour-coded results

### Screenshots

| Forward (green) | Backward (blue) | Viterbi (orange) |
|:-:|:-:|:-:|
| ![Forward](images/1.png) | ![Backward](images/2.png) | ![Viterbi](images/3.png) |

---

## Worked Example

**Model:** N = 2, M = 2, O = (0, 1, 0), T = 3

```
π = [0.60, 0.50]

A = [[0.70, 0.30],    B = [[0.50, 0.50],
     [0.30, 0.70]]         [0.10, 0.90]]
```

**Forward result:** P(O | λ) = **6.75 × 10⁻²**

**Viterbi result:** Q* = S0 → S0 → S0, P(Q*, O | λ) = **3.675 × 10⁻²**

The Backward algorithm produces the same probability as Forward (6.75 × 10⁻²), confirming correctness.

---

## Project Structure

```
Hidden_Markov_Models/
├── WindowsFormsApplication1/
│   ├── Form1.cs                   # HMM algorithms + GUI handlers
│   ├── Program.cs                 # Application entry point
│   ├── WindowsFormsApplication1.csproj
│   └── Properties/
├── images/
│   ├── 1.png                      # Forward algorithm screenshot
│   ├── 2.png                      # Backward algorithm screenshot
│   └── 3.png                      # Viterbi algorithm screenshot
├── documentation/
│   ├── hmm_report.tex
│   └── hmm_report.pdf
└── WindowsFormsApplication1.sln
```

---

## How to Run

1. Open `WindowsFormsApplication1.sln` in **Visual Studio 2010** (or later).
2. Build the solution (x86, Debug or Release).
3. Run the application.
4. Set N and M, click **Setup Matrices**, fill in the grids and observation sequence, choose an algorithm, and click **COMPUTE**.
