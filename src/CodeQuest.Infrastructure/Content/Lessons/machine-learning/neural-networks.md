## One neuron

A neural network is built from small units called **neurons** (or nodes). A neuron multiplies each input by a **weight**, adds them up, and adds a **bias**:

```python
def neuron(inputs, weights, bias):
    return sum(x * w for x, w in zip(inputs, weights)) + bias

print(f"{neuron([2.0, 3.0], [0.5, -1.0], 1.0):.1f}")   # -1.0
```

That is the same weighted sum you met in linear and logistic regression. The weights and the bias are what training adjusts.

?> What is the output for inputs `[1, 4]`, weights `[3, 0.5]` and bias `-2`?
- `5`
- `7`
+ `3`
- `1`
hint: Multiply in pairs, add, then add the bias.
why: 1 * 3 + 4 * 0.5 = 5, and 5 + (-2) = 3.

## Activation functions

After the sum, a neuron passes the result through an **activation function**. Two common ones:

- **ReLU**: `max(0, z)`. Negative values become 0, positive values pass unchanged.
- **Sigmoid**: `1 / (1 + e^-z)`. Squeezes any number into the range 0 to 1.

```python
import math

def relu(z):
    return max(0.0, z)

def sigmoid(z):
    return 1 / (1 + math.exp(-z))

print(relu(-3), relu(2.5))           # 0.0 2.5
print(f"{sigmoid(0):.2f} {sigmoid(2):.2f}")   # 0.50 0.88
```

Why bother? A weighted sum of weighted sums is still just a weighted sum. Without an activation in between, a hundred layers could only draw the same straight boundaries as one.

?> What is `relu(-7)`?
+ `0`
- `-7`
- `7`
- `0.5`
hint: ReLU is `max(0, z)`.
why: `max(0, -7)` is 0.

## Layers and the forward pass

Neurons are arranged in **layers**. Every neuron in a layer reads the outputs of the layer before it. Layers between input and output are called **hidden layers**. Computing the output from the input, layer by layer, is the **forward pass**.

"Exactly one of two switches is on" (XOR) cannot be separated by one straight line. A hidden layer with two neurons solves it. Here the weights are chosen by hand:

```python
def relu(z):
    return max(0, z)

def network(a, b):
    h1 = relu(a + b)          # how many are on
    h2 = relu(a + b - 1)      # fires only if both are on
    return h1 - 2 * h2

for a, b in [(0, 0), (0, 1), (1, 0), (1, 1)]:
    print(a, b, "->", network(a, b))
```

The outputs are 0, 1, 1 and 0. The hidden neurons make new features that the output neuron can combine.

?> In the network above, what are `h1` and `h2` when `a = 1` and `b = 1`?
- `h1 = 1`, `h2 = 1`
+ `h1 = 2`, `h2 = 1`
- `h1 = 2`, `h2 = 0`
- `h1 = 0`, `h2 = 2`
hint: Put 1 and 1 into both formulas.
why: h1 = relu(2) = 2 and h2 = relu(1) = 1, so the output is 2 - 2 * 1 = 0.

## How the weights are learned

Real networks are not set by hand. Training starts with random weights, runs a forward pass, and measures the **loss** (how wrong the output is). **Backpropagation** then works out, from the output back towards the input, how much each weight contributed to that loss. Gradient descent nudges every weight a small step downhill. Repeat many times.

In scikit-learn (not run in the app):

```python
from sklearn.neural_network import MLPClassifier

X = [[0, 0], [0, 1], [1, 0], [1, 1]]
y = [0, 1, 1, 0]
model = MLPClassifier(hidden_layer_sizes=(8,), solver="lbfgs", random_state=1)
model.fit(X, y)
print(model.predict(X))   # [0 1 1 0]
```

Networks shine on large amounts of data such as images, sound and text. For a small table, a linear model or a tree is often just as good and easier to explain. Scale your features here too.

?> What does backpropagation compute?
- The labels for the test data
- How many layers the network needs
+ How each weight affects the loss
- A random starting point
hint: Gradient descent needs to know which way is downhill for each weight.
why: It gives the gradient of the loss with respect to every weight, and gradient descent uses that to update them.
