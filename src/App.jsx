import { useState } from "react";
import Menu from "./Menu"
import { Routes, Route } from "react-router";
import Kezdolap from "./oldalak/Kezdolap";
import Termekek from "./oldalak/Termekek";
import Kapcsolat from "./oldalak/Kapcsolat";

export default function App() {
    const [kivalasztottNyelv, setKivalasztottNyelv] = useState("hu");

    return (
        <div className="oldal">
            <Menu uzletNev="ShinyCars" alcim="A technika fölött járunk" 
            kivalasztottNyelv={kivalasztottNyelv} nyelvValtozas={setKivalasztottNyelv} />

            <main>
                <h1>Üdvözlünk a shinyCars-ban!</h1>
                <p>Ismerkedj meg a termékeinkkel!</p>
                

            <Routes>
              <Route path="/" element={<Kezdolap />} />
              <Route path="/termekek" element={<Termekek />} />
              <Route path="/kapcsolat" element={<Kapcsolat />} />
            </Routes>

            </main>
        </div>
    );
}
