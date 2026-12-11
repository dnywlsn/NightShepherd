# Makes the light and UI pictures: darkness.png (dark with a soft hole), glow.png (warm light),
# circle.png and ring.png (joystick and shadows). Run: python3 tools/make_polish_art.py
# Then copy the 4 files into Assets/Sprites.
import numpy as np
from PIL import Image


def smooth(a, b, x):
    t = np.clip((x - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


def distance(n):
    # distance from the middle, 1.0 at the edge of the picture
    y, x = np.mgrid[0:n, 0:n]
    c = (n - 1) / 2
    return np.sqrt((x - c) ** 2 + (y - c) ** 2) / (n / 2)


def save(arr, name):
    Image.fromarray(arr).save(name)


# darkness: transparent in the middle, dark blue outside
r = distance(1024)
a = 0.74 * smooth(0.05, 0.11, r)
img = np.zeros((1024, 1024, 4), np.uint8)
img[..., 0], img[..., 1], img[..., 2] = 6, 10, 34
img[..., 3] = (a * 255).astype(np.uint8)
save(img, "darkness.png")

# glow: warm soft light
r = distance(256)
a = 0.34 * (1 - smooth(0, 1, r)) ** 1.6
img = np.zeros((256, 256, 4), np.uint8)
img[..., 0], img[..., 1], img[..., 2] = 255, 196, 96
img[..., 3] = (a * 255).astype(np.uint8)
save(img, "glow.png")

# circle and ring (white, colour is set in Unity)
r = distance(128)
a = 1 - smooth(0.93, 1.0, r)
img = np.full((128, 128, 4), 255, np.uint8)
img[..., 3] = (a * 255).astype(np.uint8)
save(img, "circle.png")

a = (1 - smooth(0.93, 1.0, r)) * smooth(0.80, 0.86, r)
img = np.full((128, 128, 4), 255, np.uint8)
img[..., 3] = (a * 255).astype(np.uint8)
save(img, "ring.png")
