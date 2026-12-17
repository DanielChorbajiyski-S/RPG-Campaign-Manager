interface InitialProps {
  name: string;
  size?: number;
  imageUrl?: string | null;
}

/** A round mark for a person or character: their picture, or the first letter of the name. */
export function Initial({ name, size = 36, imageUrl }: InitialProps) {
  const style = { width: size, height: size, fontSize: size * 0.5 };

  if (imageUrl) {
    return <img className="initial initial--image" src={imageUrl} alt="" style={style} />;
  }

  return (
    <span className="initial" style={style} aria-hidden="true">
      {name.trim().charAt(0).toUpperCase() || '?'}
    </span>
  );
}
