using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_InGame : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private Slider slider;

    [SerializeField] private Image dashImage;
    [SerializeField] private Image parryImage;
    [SerializeField] private Image crystalImage;
    [SerializeField] private Image swordImage;
    [SerializeField] private Image blackholeImage;
    [SerializeField] private Image flaskImage;
    [SerializeField] private TextMeshProUGUI Health;


    private SkillManager skills;

    

    void Start()
    {
        if (playerStats != null)
            playerStats.onHealthChange += UpdateHealthUI;

        skills = SkillManager.Instance;
        UpdateHealthUI();
    }

    
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.LeftShift) && skills.dash.dashUnlocked)
            SetCoolDown(dashImage);
        if (Input.GetKeyDown(KeyCode.Q) && skills.parry.parryUnlocked)
            SetCoolDown(parryImage);
        if (Input.GetKeyDown(KeyCode.F) && skills.crystal.crystalUnlocked)
            SetCoolDown(crystalImage);
        if (Input.GetKeyUp(KeyCode.Mouse1) && skills.sword.swordUnlocked)
            SetCoolDown(swordImage);
        if (Input.GetKeyUp(KeyCode.R) && skills.blackhole.blackHoleUnlocked && blackholeImage.fillAmount <= 0)
            SetCoolDown(blackholeImage);
        if (Input.GetKeyDown(KeyCode.Alpha1) && Inventory.Instance.GetEquipment(EquipmentType.Flask) != null)
            SetCoolDown(flaskImage);

        CheckCoolDown(dashImage, skills.dash.coolDown);
        CheckCoolDown(parryImage, skills.parry.coolDown);
        CheckCoolDown(crystalImage, skills.crystal.coolDown);
        CheckCoolDown(swordImage, skills.sword.coolDown);
        CheckCoolDown(blackholeImage, skills.blackhole.coolDown);
        CheckCoolDown(flaskImage, Inventory.Instance.flaskCooldown);
    }

    

    private void UpdateHealthUI()
    {
        slider.maxValue = playerStats.GetMaxHealthValue();
        slider.value = playerStats.currentHealth;
        Health.text = slider.value.ToString() + "/" + slider.maxValue.ToString();
    }

    private void SetCoolDown(Image _image)
    {
        if(_image.fillAmount <= 0)
            _image.fillAmount = 1;
    }

    private void CheckCoolDown(Image _image, float _cooldown)
    {
        if (_image.fillAmount > 0)
            _image.fillAmount -= 1 / _cooldown * Time.deltaTime;
    }
}
