export default function Menu(adatok) {
  return (
    <header className="fejlec">
      <div className="marka">
        <img className="marka-logo" src="/img/shinycars.png" alt="ShinyCars logó" />
        
      </div>

      <nav>
        <a href="/">Kezdőoldal</a>
        <a href="/termekek">Termékek</a>
        <a href="/kapcsolat">Kosár</a>
      </nav>

      <select aria-label="Nyelv" value={adatok.kivalasztottNyelv} onChange={(esemeny) => adatok.nyelvValtozas(esemeny.target.value)}>
        
        <option value="hu">Magyar</option>
        <option value="en">English</option>
      </select>
    </header>
  );
}
