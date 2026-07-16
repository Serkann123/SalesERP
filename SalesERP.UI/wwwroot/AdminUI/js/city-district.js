
window.initCityDistrict = async function (
    citySelector, districtSelector, apiUrl,
    selectedCity = '', selectedDistrict = ''
) {
    const citySelect = document.querySelector(citySelector);
    const districtSelect = document.querySelector(districtSelector);
    if (!citySelect || !districtSelect) return;

    const $city = () => window.jQuery && window.jQuery(citySelect);
    const $district = () => window.jQuery && window.jQuery(districtSelect);
    const refreshSelect2 = (el) => el().data?.('select2') && el().trigger('change.select2');
    const districtDefaultLabel =
        districtSelect.querySelector('option[value=""]')?.textContent?.trim()
        || districtSelect.dataset.placeholder
        || 'Tüm ilçeler';

    try {
        const cities = await fetch(apiUrl).then(r => r.json());

        cities.forEach(city => citySelect.add(new Option(city.name, city.name)));
        refreshSelect2($city);

        function fillDistricts(cityName, currentSelected = '') {
            districtSelect.innerHTML = '';
            const defaultOption = new Option(districtDefaultLabel, '');
            if (!currentSelected) defaultOption.selected = true;
            districtSelect.add(defaultOption);

            const cityData = cities.find(x => x.name === cityName);
            if (!cityData?.districts) return refreshSelect2($district);

            cityData.districts.forEach(d => {
                const opt = new Option(d.name, d.name);
                if (d.name === currentSelected) opt.selected = true;
                districtSelect.add(opt);
            });
            refreshSelect2($district);
        }

        if (selectedCity) {
            citySelect.value = selectedCity;
            refreshSelect2($city);
            fillDistricts(selectedCity, selectedDistrict);
        }

        if ($city().data?.('select2')) {
            $city().on('change', function () { fillDistricts(this.value); });
        } else {
            citySelect.addEventListener('change', function () { fillDistricts(this.value); });
        }

    } catch (e) {
        // Şehir/ilçe yüklenemedi
        if (typeof showToast === 'function') {
            showToast('Hata', 'Şehir/ilçe bilgileri yüklenemedi.', 'error');
        }
    }
};