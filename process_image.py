# process_image.py
import cv2, argparse

def main():
    p = argparse.ArgumentParser()
    p.add_argument("input_path")
    p.add_argument("output_path")
    p.add_argument("gray", type=int, help="1=grayscale,0=no")
    p.add_argument("blur", type=int, help="kernel size (odd)")
    args = p.parse_args()

    img = cv2.imread(args.input_path)
    if img is None:
        raise FileNotFoundError(f"No se lee {args.input_path}")

    # escala
    if args.gray == 1:
        img = cv2.cvtColor(img, cv2.COLOR_BGR2GRAY)
        img = cv2.cvtColor(img, cv2.COLOR_GRAY2BGR)

    # blur si es impar y >0
    k = args.blur
    if k > 0 and k % 2 == 1:
        img = cv2.GaussianBlur(img, (k, k), 0)

    cv2.imwrite(args.output_path, img)
    print("OK")

if __name__ == "__main__":
    main()
