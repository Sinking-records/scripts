using UnityEngine;

public class GlassDoor1 : Interactable
{
    private bool _isOpen = false;

    // Start ja Update on poistettu, jos ne ovat tyhjiä (parantaa suorituskykyä)

    protected override void Interact()
    {
        // Jos ovi on kiinni, avataan se
        if (!_isOpen)
        {
            transform.Rotate(0, 90, 0);
            _isOpen = true;
        }
        // Jos ovi on auki, suljetaan se
        else
        {
            transform.Rotate(0, -90, 0);
            _isOpen = false;
        }
    }
}
