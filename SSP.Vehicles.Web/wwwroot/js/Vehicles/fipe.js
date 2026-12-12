const automaker = document.getElementById("automaker");
const brandsList = document.getElementById("brandsList");

async function getBrands() {
    const response = await fetch("/Fipe/GetBrands");
    const brands = await response.json();

    automaker.addEventListener("input", () => {

        const search = automaker.value.toLowerCase();

        brandsList.innerHTML = "";

        const filteredBrands = brands
            .filter(brand => brand.name.toLowerCase().includes(search))
            .slice(0, 10);

        filteredBrands.forEach(brand => {
            
            const option = document.createElement("option");

            option.value = brand.name;
            option.dataset.code = brand.code;

            brandsList.appendChild(option);
        });
    });
}

getBrands();