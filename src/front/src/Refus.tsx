/** Un refus du métier : `role="alert"` le fait lire tout de suite par les lecteurs d'écran */
export const Refus = ({ message }: { message: string }) => (
  <p className="refus" role="alert">
    {message}
  </p>
)
